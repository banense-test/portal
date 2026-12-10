using System.Transactions;
using Npgsql;
using Portal.Auditoria;
using Portal.Identidad;

namespace Portal.Jornada;

/// <summary>CLS-002 FichajeService — Information Expert del régimen del par
/// (CON-007) y del régimen de correcciones (CON-008). La conversión
/// Europe/Madrid → UTC ocurre aquí, en la frontera REST del subsistema
/// (ADR-008, CON-015); ni la presentación ni la base convierten.
/// UC-001 NO escribe rastro (la lista cerrada de NFR-003 no incluye el fichaje
/// del empleado); UC-005 SÍ, en la misma transacción (ADR-003).</summary>
public sealed class FichajeService(
    IRepositorioFichajes fichajes,
    IEntradaRastro rastro,
    ILecturaLdapDirectorio directorio)
{
    public ConfirmacionFichaje Registrar(DateTimeOffset marcaClienteMadrid, string claveIdempotencia, string sam)
    {
        if (string.IsNullOrWhiteSpace(claveIdempotencia))
            throw new ArgumentException("La clave de idempotencia del reintento es obligatoria (FR-013).", nameof(claveIdempotencia));

        // ADR-008: la conversión ocurre en la frontera REST; un offset ajeno se rechaza.
        var marcaUtc = HorasMadrid.MadridAUtc(marcaClienteMadrid);
        var fechaNatural = DateOnly.FromDateTime(HorasMadrid.UtcAMadrid(marcaUtc).Date); // fecha natural Europe/Madrid (CON-007)

        // FR-013: el POST repetido recibe LA MISMA confirmación — éxito con resultado conocido.
        var previo = fichajes.ObtenerPorClaveIdempotencia(claveIdempotencia);
        if (previo is not null) return ConfirmacionDe(previo);

        // CON-007: extremo según el par del día; máximo un par por empleado y día natural.
        var par = fichajes.CargarPar(sam, fechaNatural);
        var extremo = par is null
            ? "entrada"
            : par.SalidaUtc is null ? "salida"
            : throw new FichajeReglaException("CON-007: el par del día ya está completo — como máximo un par por empleado y día natural.");

        var nuevo = new ClockingRecord(0, sam, extremo, marcaUtc, fechaNatural, claveIdempotencia);
        long idFichaje;
        try
        {
            idFichaje = fichajes.Insertar(nuevo);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            // Carrera del reintento: otra copia del mismo POST aterrizó primero (FR-013).
            var ganadora = fichajes.ObtenerPorClaveIdempotencia(claveIdempotencia)
                ?? throw new FichajeReglaException("CON-007: la carrera del reintento chocó con el tope de un par por día natural.");
            return ConfirmacionDe(ganadora);
        }

        return new ConfirmacionFichaje(sam, extremo, marcaClienteMadrid, marcaUtc, idFichaje);
    }

    public ResultadoCorreccion CorregirOInsertar(CorreccionCommand cmd, string autor)
    {
        // CON-008: motivo exigido; solo RRHH llega aquí — la guarda la evalúa el ApiController (CON-026).
        if (string.IsNullOrWhiteSpace(cmd.Motivo))
            throw new FichajeReglaException("CON-008: el motivo de la corrección o inserto es exigido.");

        var entradaUtc = ConvertirSiCorresponde(cmd.EntradaMadrid, cmd.FechaNatural);
        var salidaUtc = ConvertirSiCorresponde(cmd.SalidaMadrid, cmd.FechaNatural);
        if (entradaUtc is null && salidaUtc is null)
            throw new FichajeReglaException("UC-005: al menos un extremo del par es necesario.");
        if (entradaUtc is not null && salidaUtc is not null && salidaUtc.Value < entradaUtc.Value)
            throw new FichajeReglaException("UC-005: el par debe ser coherente — la salida no precede a la entrada.");

        var parOriginal = fichajes.CargarPar(cmd.SamEmpleado, cmd.FechaNatural);
        var reemplazaEntrada = entradaUtc is not null && parOriginal?.EntradaUtc is not null;
        var reemplazaSalida = salidaUtc is not null && parOriginal?.SalidaUtc is not null;

        // V3 de UC-005: el inserto completo lleva ambos extremos NUEVOS en una operación;
        // la corrección lleva un extremo por operación — el rastro audita cada fichaje (NFR-003).
        if ((reemplazaEntrada || reemplazaSalida) && entradaUtc is not null && salidaUtc is not null)
            throw new FichajeReglaException("UC-005: la corrección lleva un extremo por operación; el inserto completo lleva ambos extremos nuevos.");

        long? idOriginal = null;
        string? valorAnterior = null;
        if (reemplazaEntrada)
        {
            idOriginal = fichajes.IdFichajeDe(cmd.SamEmpleado, cmd.FechaNatural, "entrada");
            valorAnterior = Describe("entrada", parOriginal!.EntradaUtc!.Value); // CON-008: el valor anterior SOLO aquí
        }
        else if (reemplazaSalida)
        {
            idOriginal = fichajes.IdFichajeDe(cmd.SamEmpleado, cmd.FechaNatural, "salida");
            valorAnterior = Describe("salida", parOriginal!.SalidaUtc!.Value);
        }

        // ADR-003: dato + rastro en LA MISMA transacción; si algo cae, nada queda huérfano.
        long idPrimero;
        using (var alcance = new TransactionScope(
                   TransactionScopeOption.Required,
                   new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
                   TransactionScopeAsyncFlowOption.Enabled))
        {
            var ids = new List<long>();
            if (entradaUtc is not null)
                ids.Add(fichajes.Insertar(new ClockingRecord(0, cmd.SamEmpleado, "entrada", entradaUtc.Value, cmd.FechaNatural, ClaveIdempotencia: null)));
            if (salidaUtc is not null)
                ids.Add(fichajes.Insertar(new ClockingRecord(0, cmd.SamEmpleado, "salida", salidaUtc.Value, cmd.FechaNatural, ClaveIdempotencia: null)));

            // TBL-002 (CON-008): id_fichaje_original y valor_anterior SOLO en la corrección de un extremo existente.
            // PUNTO DE REWORK (feedback al Designer, no se rodea): la sustitución de un extremo existente
            // choca con uq_fichajes_par_empleado_dia (TBL-001) — CON-008 (original conservado) y CON-007
            // (un par por día) no coexisten con el índice parcial actual. La transacción única garantiza
            // que el caso caiga LIMPIO — ni dato ni rastro quedan escritos.
            fichajes.InsertarCorreccion(idOriginal, ids[0], valorAnterior, cmd.Motivo, autor);

            // NFR-003, lista cerrada: esta operación SÍ escribe rastro uniforme, misma transacción.
            rastro.Record(new EntradaRastro(
                OperacionesRastro.CorregirOInsertarFichaje,
                "fichajes",
                $"{cmd.SamEmpleado}:{cmd.FechaNatural:yyyy-MM-dd}",
                autor,
                DateTimeOffset.UtcNow,
                ValorAnterior: valorAnterior,
                Motivo: cmd.Motivo));

            idPrimero = ids[0];
            alcance.Complete();
        }

        // COMP-005 por INT-002 (CON-004/CON-012): el nombre de AD, sin copia local.
        return new ResultadoCorreccion(cmd.SamEmpleado, cmd.FechaNatural, directorio.GetFullName(cmd.SamEmpleado), [idPrimero]);
    }

    private DateTimeOffset? ConvertirSiCorresponde(DateTimeOffset? marcaMadrid, DateOnly fechaNatural)
    {
        if (marcaMadrid is null) return null;
        var marcaUtc = HorasMadrid.MadridAUtc(marcaMadrid.Value); // FR-013/ADR-008: offset ajeno rechazado
        var natural = DateOnly.FromDateTime(HorasMadrid.UtcAMadrid(marcaUtc).Date);
        if (natural != fechaNatural)
            throw new FichajeReglaException("CON-007: el par pertenece a una única fecha natural — ningún extremo cruza la medianoche.");
        return marcaUtc;
    }

    private static string Describe(string extremo, DateTimeOffset marcaUtc) =>
        $"{extremo} {HorasMadrid.UtcAMadrid(marcaUtc):HH:mm}";

    private static ConfirmacionFichaje ConfirmacionDe(ClockingRecord fila) =>
        new(fila.SamAccountName, fila.Extremo, HorasMadrid.UtcAMadrid(fila.MarcaUtc), fila.MarcaUtc, fila.IdFichaje);
}

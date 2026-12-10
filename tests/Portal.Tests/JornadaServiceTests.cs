using Portal.Auditoria;
using Portal.Jornada;
using Xunit;

namespace Portal.Tests;

/// <summary>Cobertura BLACK-BOX + WHITE-BOX del núcleo COMP-002 contra un
/// repositorio sustituto (CON-027): cada rama de decisión del régimen del par
/// (CON-007), de la deduplicación (FR-013), de la frontera horaria (ADR-008)
/// y del régimen de correcciones (CON-008, NFR-003).</summary>
public class JornadaServiceTests
{
    private static readonly DateTimeOffset EntradaMadrid = new(2026, 6, 22, 8, 2, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset SalidaMadrid = new(2026, 6, 22, 17, 30, 0, TimeSpan.FromHours(2));
    private static readonly DateOnly Dia = new(2026, 6, 22);

    private sealed class RepoEnMemoria : IRepositorioFichajes
    {
        private long _secuencia;
        public List<ClockingRecord> Filas = new();
        public List<(long? Original, long Corregido, string? ValorAnterior, string Motivo, string Autor)> Correcciones = new();

        public long Insertar(ClockingRecord f)
        {
            var id = ++_secuencia;
            Filas.Add(f with { IdFichaje = id });
            return id;
        }

        public ClockingRecord? ObtenerPorClaveIdempotencia(string clave) =>
            Filas.FirstOrDefault(x => x.ClaveIdempotencia == clave);

        public ParJornada? CargarPar(string sam, DateOnly fecha)
        {
            var delDia = Filas.Where(x => x.SamAccountName == sam && x.FechaNatural == fecha).ToList();
            if (delDia.Count == 0) return null;
            return new ParJornada(sam, fecha,
                delDia.FirstOrDefault(x => x.Extremo == "entrada")?.MarcaUtc,
                delDia.FirstOrDefault(x => x.Extremo == "salida")?.MarcaUtc);
        }

        public long? IdFichajeDe(string sam, DateOnly fecha, string extremo) =>
            Filas.FirstOrDefault(x => x.SamAccountName == sam && x.FechaNatural == fecha && x.Extremo == extremo)?.IdFichaje;

        public long InsertarCorreccion(long? original, long corregido, string? valorAnterior, string motivo, string autor)
        {
            Correcciones.Add((original, corregido, valorAnterior, motivo, autor));
            return Correcciones.Count;
        }
    }

    private sealed class RastroEspia : IEntradaRastro
    {
        public List<EntradaRastro> Entradas = new();
        public void Record(EntradaRastro entrada) => Entradas.Add(entrada);
    }

    private static (FichajeService Svc, RepoEnMemoria Repo, RastroEspia Rastro) Monta() =>
    {
        var repo = new RepoEnMemoria();
        var rastro = new RastroEspia();
        return (new FichajeService(repo, rastro, SustitutoLdap.PlantelConHuecos()), repo, rastro);
    };

    // ---- UC-001: régimen del par (CON-007) y deduplicación (FR-013) ----

    [Fact]
    public void Sin_par_del_dia_registra_entrada()
    {
        var (svc, repo, _) = Monta();
        var c = svc.Registrar(EntradaMadrid, "k1", "empleado01");
        Assert.Equal("entrada", c.Extremo);
        Assert.Equal("empleado01", c.SamAccountName);
        Assert.Equal(new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), c.MarcaUtcGuardada); // ADR-008
        Assert.Single(repo.Filas);
    }

    [Fact]
    public void Par_abierto_registra_salida()
    {
        var (svc, repo, _) = Monta();
        svc.Registrar(EntradaMadrid, "k1", "empleado01");
        var c = svc.Registrar(SalidaMadrid, "k2", "empleado01");
        Assert.Equal("salida", c.Extremo);
        Assert.Equal(2, repo.Filas.Count);
    }

    [Fact]
    public void Par_completo_se_rechaza_CON007()
    {
        var (svc, _, _) = Monta();
        svc.Registrar(EntradaMadrid, "k1", "empleado01");
        svc.Registrar(SalidaMadrid, "k2", "empleado01");
        Assert.Throws<FichajeReglaException>(() => svc.Registrar(new DateTimeOffset(2026, 6, 22, 12, 0, 0, TimeSpan.FromHours(2)), "k3", "empleado01"));
    }

    [Fact]
    public void Clave_repetida_devuelve_LA_MISMA_confirmacion_y_no_reescribe_FR013()
    {
        var (svc, repo, rastro) = Monta();
        var primera = svc.Registrar(EntradaMadrid, "k1", "empleado01");
        var segunda = svc.Registrar(EntradaMadrid, "k1", "empleado01");
        Assert.Equal(primera, segunda); // récord por valor: LA MISMA confirmación
        Assert.Single(repo.Filas);      // un solo registro — una acción, una cola, una entidad
        Assert.Empty(rastro.Entradas);  // UC-001 NO escribe rastro (lista cerrada NFR-003)
    }

    [Fact]
    public void Marca_con_offset_ajeno_se_rechaza_y_el_repositorio_no_se_toca()
    {
        var (svc, repo, _) = Monta();
        var ajena = new DateTimeOffset(2026, 6, 22, 8, 2, 0, TimeSpan.Zero); // no es Europe/Madrid
        Assert.Throws<ArgumentException>(() => svc.Registrar(ajena, "k1", "empleado01"));
        Assert.Empty(repo.Filas); // la conversión ocurre PRIMERO (ADR-008)
    }

    [Fact]
    public void Clave_de_idempotencia_vacia_se_rechaza()
    {
        var (svc, _, _) = Monta();
        Assert.Throws<ArgumentException>(() => svc.Registrar(EntradaMadrid, "  ", "empleado01"));
    }

    // ---- UC-005: régimen de correcciones (CON-008) ----

    [Fact]
    public void Correccion_sin_motivo_se_rechaza()
    {
        var (svc, _, _) = Monta();
        Assert.Throws<FichajeReglaException>(() =>
            svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, null, SalidaMadrid, ""), "rrhh01"));
    }

    [Fact]
    public void Correccion_sin_extremos_se_rechaza()
    {
        var (svc, _, _) = Monta();
        Assert.Throws<FichajeReglaException>(() =>
            svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, null, null, "perdido"), "rrhh01"));
    }

    [Fact]
    public void Extremo_fuera_de_la_fecha_natural_se_rechaza_CON007()
    {
        var (svc, _, _) = Monta();
        var otroDia = new DateTimeOffset(2026, 6, 23, 8, 0, 0, TimeSpan.FromHours(2));
        Assert.Throws<FichajeReglaException>(() =>
            svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, otroDia, null, "errata"), "rrhh01"));
    }

    [Fact]
    public void Salida_antes_que_entrada_se_rechaza()
    {
        var (svc, _, _) = Monta();
        var salidaTemprana = new DateTimeOffset(2026, 6, 22, 7, 0, 0, TimeSpan.FromHours(2));
        Assert.Throws<FichajeReglaException>(() =>
            svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, EntradaMadrid, salidaTemprana, "inserto"), "rrhh01"));
    }

    [Fact]
    public void Inserto_completo_en_dia_blanco_graba_par_y_rastro_nulo()
    {
        var (svc, repo, rastro) = Monta();
        var r = svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, EntradaMadrid, SalidaMadrid, "olvido total"), "rrhh01");
        Assert.Equal(2, repo.Filas.Count);
        Assert.Equal(2, r.IdsFichajes.Count);
        var correccion = Assert.Single(repo.Correcciones);
        Assert.Null(correccion.Original);       // inserto puro: sin original (CON-008)
        Assert.Null(correccion.ValorAnterior);  // y sin valor anterior
        Assert.Equal("olvido total", correccion.Motivo);
        var entrada = Assert.Single(rastro.Entradas); // NFR-003: SÍ rastro, misma transacción
        Assert.Equal(Portal.Auditoria.OperacionesRastro.CorregirOInsertarFichaje, entrada.Operacion);
        Assert.Equal("Ana Álvarez", r.NombreCompleto); // FullName desde el sustituto LDAP (CON-012)
    }

    [Fact]
    public void Inserto_de_salida_faltante_puente_del_flujo_A1()
    {
        // Flujo A1 agotado (FR-013): el empleado comunica y RRHH inserta la salida (FR-005).
        var (svc, repo, rastro) = Monta();
        svc.Registrar(EntradaMadrid, "k1", "empleado01");
        var r = svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, null, SalidaMadrid, "llegó tras 5 min sin red"), "rrhh01");
        Assert.Equal(2, repo.Filas.Count);
        var entrada = Assert.Single(rastro.Entradas);
        Assert.Null(entrada.ValorAnterior); // inserto puro: sin valor anterior
        Assert.Equal("rrhh01", entrada.Autor);
        Assert.NotEmpty(r.IdsFichajes);
    }

    [Fact]
    public void Correccion_de_un_extremo_existente_registra_valor_anterior_y_fila_nueva()
    {
        var (svc, repo, rastro) = Monta();
        svc.Registrar(EntradaMadrid, "k1", "empleado01"); // par abierto: solo entrada
        svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, new DateTimeOffset(2026, 6, 22, 8, 15, 0, TimeSpan.FromHours(2)), null, "hora errada"), "rrhh01");
        var entrada = Assert.Single(rastro.Entradas);
        Assert.Equal("entrada 08:02", entrada.ValorAnterior); // CON-008: el valor anterior solo aquí
        Assert.Equal(2, repo.Filas.Count);                    // el original NO se sobrescribe: fila nueva
    }

    [Fact]
    public void Corregir_un_extremo_y_insertar_otro_en_una_operacion_se_rechaza()
    {
        var (svc, _, _) = Monta();
        svc.Registrar(EntradaMadrid, "k1", "empleado01"); // par abierto: solo entrada
        Assert.Throws<FichajeReglaException>(() =>
            svc.CorregirOInsertar(new CorreccionCommand("empleado01", Dia, new DateTimeOffset(2026, 6, 22, 8, 15, 0, TimeSpan.FromHours(2)), SalidaMadrid, "mixto"), "rrhh01"));
    }
}

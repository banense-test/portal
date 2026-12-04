using Portal.Contracts;
using Portal.Persistence;

namespace Portal.Clockings;

/// <summary>
/// CLS-011 — COMP-004, implementa INT-002.
///
/// Las seis dependencias entran por constructor y ninguna es una clase concreta
/// de otro modulo: dos son contratos de subsistema de Portal.Contracts y dos son
/// la frontera de persistencia de Portal.Persistence. Es el punto de inyeccion
/// que la prueba usa para sustituir el reloj, el repositorio y la sesion.
///
/// FicharAsync NO invoca la auditoria. Es deliberado y es la propiedad que mas
/// facil se rompe: NFR-003 audita la correccion o insercion de RRHH, no la
/// pulsacion del empleado, y anadir un registro ahi seria una quinta ruta que
/// ningun requisito nombra que ademas carga el unico camino con umbral de un
/// segundo (SS-F-08, SS-P-02, ADR-004).
/// </summary>
public sealed class ServicioDeFichajes : IRegistroDeFichajes
{
    private readonly IUnidadDeTrabajo _unidad;
    private readonly IMarcasDeFichaje _marcas;
    private readonly IRegistroDeAuditoria _auditoria;
    private readonly ISesionDeUsuario _sesion;
    private readonly TimeProvider _reloj;
    private readonly TimeZoneInfo _zona;

    public ServicioDeFichajes(
        IUnidadDeTrabajo unidad,
        IMarcasDeFichaje marcas,
        IRegistroDeAuditoria auditoria,
        ISesionDeUsuario sesion,
        TimeProvider reloj,
        TimeZoneInfo zona)
    {
        _unidad = unidad;
        _marcas = marcas;
        _auditoria = auditoria;
        _sesion = sesion;
        _reloj = reloj;
        _zona = zona;
    }

    public async Task<DiaDeFichaje> EstadoDelDiaAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        var hoy = CalculadoraDePeriodo.DiaLocal(_reloj.GetUtcNow(), _zona);
        var ventana = CalculadoraDePeriodo.VentanaDelDia(hoy, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);
        return CompositorDeDias.DelDia(marcas, _zona);
    }

    /// <summary>
    /// UC-001. El instante y la clave llegan como parametros y no se generan
    /// aqui: es CON-021 y ADR-003 convertidos en firma.
    ///
    /// El orden de las tres comprobaciones es lo que hace correcta la operacion, y
    /// las dos primeras existen para que un acto ya registrado devuelva su marca
    /// en lugar de producir un error:
    ///
    ///   1. la clave ya existe -> es un reintento, y se devuelve la marca ORIGINAL
    ///      con su hora original;
    ///   2. el dia ya tiene una marca de ese mismo tipo con otra clave -> el acto
    ///      ya esta registrado (doble clic, pestana abierta desde hace media hora)
    ///      y se devuelve la guardada. Es el arbitraje que el indice unico por dia
    ///      y tipo hace en el motor, aplicado aqui para que el desenlace y el
    ///      mensaje no dependan de que almacen este puesto;
    ///   3. ninguna de las dos: el dia tiene que admitir la marca, y si no la
    ///      admite es un error de verdad —pedir la salida de un dia sin entrada—.
    ///
    /// Invertir 2 y 3 hacia que un doble clic devolviera «el dia no admite esa
    /// marca» cuando el fichaje estaba registrado, que es exactamente la duda que
    /// AC-001 prohibe por la via de la desconfianza.
    /// </summary>
    public async Task<ResultadoDeFichaje> FicharAsync(
        IdDeAd empleado,
        TipoDeMarca tipo,
        DateTimeOffset instantePulsado,
        Guid clave,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);

        var yaRegistrada = await _marcas.PorClaveAsync(clave, ct);
        if (yaRegistrada is not null)
        {
            return new ResultadoDeFichaje(yaRegistrada, EsReintento: true);
        }

        var fechaLocal = CalculadoraDePeriodo.DiaLocal(instantePulsado, _zona);
        var ventana = CalculadoraDePeriodo.VentanaDelDia(fechaLocal, _zona);
        var delDia = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);
        var dia = CompositorDeDias.DelDia(delDia, _zona);

        var mismoTipo = delDia.FirstOrDefault(m => m.Tipo == tipo);
        if (mismoTipo is not null)
        {
            return new ResultadoDeFichaje(mismoTipo, EsReintento: true);
        }

        if (!ValidadorDeSecuencia.Admite(dia, tipo))
        {
            throw new SecuenciaInvalidaException(
                "El dia no admite esa marca: la salida necesita una entrada previa del mismo dia.");
        }

        var marca = new MarcaDeFichaje(
            Guid.NewGuid(),
            empleado,
            tipo,
            instantePulsado,
            fechaLocal,
            clave,
            OrigenDeMarca.Empleado);

        var persistida = await _marcas.InsertarSiNoExisteAsync(marca, ct);

        return new ResultadoDeFichaje(persistida, EsReintento: persistida.Id != marca.Id);
    }

    public async Task<IReadOnlyList<DiaDeFichaje>> MesEnCursoAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);

        var periodo = CalculadoraDePeriodo.MesDeHoy(_reloj.GetUtcNow(), _zona);
        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);
        return CompositorDeDias.Componer(marcas, _zona);
    }

    public async Task<IReadOnlyList<DiaDeFichaje>> HistoricoAsync(
        IdDeAd empleado,
        PeriodoMensual periodo,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);
        return CompositorDeDias.Componer(marcas, _zona);
    }

    /// <summary>
    /// UC-009. La unica ruta de escritura sobre el fichaje de otra persona.
    ///
    /// La marca y su rastro se confirman juntos o no se confirman: la transaccion
    /// la abre este control y no la frontera, y el servicio de auditoria escribe
    /// dentro de ella (SS-R-08, ADR-004). Si el rastro fallara, la marca no se
    /// confirma, porque accion sin rastro es justo el estado que SS-R-08 prohibe.
    /// </summary>
    public async Task<ResultadoDeCorreccion> CorregirAsync(
        IdDeAd empleado,
        CorreccionDeFichaje correccion,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        var instanteCorregido = CalculadoraDePeriodo.Componer(correccion.FechaLocal, correccion.HoraLocal, _zona);
        var ventana = CalculadoraDePeriodo.VentanaDelDia(correccion.FechaLocal, _zona);

        return await _unidad.EjecutarAsync(
            async c =>
            {
                var delDia = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, c);
                var vigente = correccion.MarcaId is { } id
                    ? delDia.FirstOrDefault(m => m.Id == id)
                    : delDia.FirstOrDefault(m => m.Tipo == correccion.Tipo);

                var valorAnterior = vigente is null
                    ? "sin marca"
                    : CalculadoraDePeriodo.AHoraLocal(vigente.InstantePulsacion, _zona)
                        .ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                var marcaCorregida = new MarcaDeFichaje(
                    vigente?.Id ?? Guid.NewGuid(),
                    empleado,
                    correccion.Tipo,
                    instanteCorregido,
                    correccion.FechaLocal,
                    vigente?.ClaveIdempotencia ?? Guid.NewGuid(),
                    OrigenDeMarca.CorreccionRrhh);

                await _marcas.SustituirAsync(marcaCorregida, c);

                await _auditoria.RegistrarCorreccionDeFichajeAsync(
                    new DatosDeCorreccionAuditada(marcaCorregida.Id, valorAnterior, correccion.Motivo),
                    c);

                return new ResultadoDeCorreccion(marcaCorregida.Id, Registrada: true);
            },
            ct);
    }

    public async Task<Stream> ExportarMesAsync(PeriodoMensual periodo, CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, _zona);
        var marcas = await _marcas.DelPeriodoCompletoAsync(ventana.Desde, ventana.Hasta, ct);

        var flujo = new MemoryStream();
        await EscritorDeInformeCsv.EscribirAsync(flujo, marcas, periodo, _zona, ct);
        flujo.Position = 0;
        return flujo;
    }
}

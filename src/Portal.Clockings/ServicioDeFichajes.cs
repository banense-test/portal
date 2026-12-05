using Portal.Contracts;
using Portal.Persistence;

namespace Portal.Clockings;

/// <summary>
/// CLS-011 — COMP-004, implementa INT-002.
///
/// Las siete dependencias entran por constructor y ninguna es una clase concreta
/// de otro modulo: tres son contratos de subsistema de Portal.Contracts y dos son
/// la frontera de persistencia de Portal.Persistence.
///
/// Las tres operaciones de lectura devuelven DiaPresentable y no el dia de
/// dominio: la fecha, la entrada, la salida, el estado y el boton salen resueltos
/// de aqui, y la capa visual no deriva ninguno (ADR-008, regla 1 del SAD).
///
/// FicharAsync NO invoca la auditoria. Es deliberado y es la propiedad que mas
/// facil se rompe: NFR-003 audita la correccion o insercion de RRHH, no la
/// pulsacion del empleado (SS-F-08, SS-P-02, ADR-004).
///
/// Las tres operaciones que reciben un empleado lo ACOTAN: el sujeto de la sesion
/// tiene que ser ese empleado, o el nivel tiene que ser RRHH. La acotacion vive
/// aqui y no solo en la pagina porque este contrato es alcanzable desde cualquier
/// consumidor del subsistema, y SS-F-02 prohibe expresamente que el control exista
/// unicamente en la capa de presentacion (CR #6).
/// </summary>
public sealed class ServicioDeFichajes : IRegistroDeFichajes
{
    private const string FormatoDeHora = "HH:mm";

    private readonly IUnidadDeTrabajo _unidad;
    private readonly IMarcasDeFichaje _marcas;
    private readonly IRegistroDeAuditoria _auditoria;
    private readonly ISesionDeUsuario _sesion;
    private readonly IExistenciaDeEmpleado _existencia;
    private readonly TimeProvider _reloj;
    private readonly TimeZoneInfo _zona;

    public ServicioDeFichajes(
        IUnidadDeTrabajo unidad,
        IMarcasDeFichaje marcas,
        IRegistroDeAuditoria auditoria,
        ISesionDeUsuario sesion,
        IExistenciaDeEmpleado existencia,
        TimeProvider reloj,
        TimeZoneInfo zona)
    {
        _unidad = unidad;
        _marcas = marcas;
        _auditoria = auditoria;
        _sesion = sesion;
        _existencia = existencia;
        _reloj = reloj;
        _zona = zona;
    }

    public async Task<DiaPresentable> EstadoDelDiaAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        await AcotarAsync(empleado, ct);

        var hoy = CalculadoraDePeriodo.DiaLocal(_reloj.GetUtcNow(), _zona);
        var ventana = CalculadoraDePeriodo.VentanaDelDia(hoy, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);

        return CompositorDeDias.APresentable(CompositorDeDias.DelDia(marcas, _zona, hoy), _zona);
    }

    /// <summary>
    /// UC-001. El instante y la clave llegan como parametros y no se generan
    /// aqui: es CON-021 y ADR-003 convertidos en firma.
    ///
    /// El orden de las tres comprobaciones es lo que hace correcta la operacion:
    ///   1. la clave ya existe -> es un reintento, y se devuelve la marca ORIGINAL;
    ///   2. el dia ya tiene una marca de ese tipo con otra clave -> el acto ya
    ///      esta registrado y se devuelve la guardada;
    ///   3. ninguna de las dos: el dia tiene que admitir la marca.
    /// </summary>
    public async Task<ResultadoDeFichaje> FicharAsync(
        IdDeAd empleado,
        TipoDeMarca tipo,
        DateTimeOffset instantePulsado,
        Guid clave,
        CancellationToken ct = default)
    {
        await AcotarAsync(empleado, ct);

        var yaRegistrada = await _marcas.PorClaveAsync(clave, ct);
        if (yaRegistrada is not null)
        {
            return new ResultadoDeFichaje(yaRegistrada, EsReintento: true, HoraLocal(yaRegistrada));
        }

        var fechaLocal = CalculadoraDePeriodo.DiaLocal(instantePulsado, _zona);
        var ventana = CalculadoraDePeriodo.VentanaDelDia(fechaLocal, _zona);
        var delDia = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);
        var dia = CompositorDeDias.DelDia(delDia, _zona, fechaLocal);

        var mismoTipo = delDia.FirstOrDefault(m => m.Tipo == tipo);
        if (mismoTipo is not null)
        {
            return new ResultadoDeFichaje(mismoTipo, EsReintento: true, HoraLocal(mismoTipo));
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

        return new ResultadoDeFichaje(persistida, EsReintento: persistida.Id != marca.Id, HoraLocal(persistida));
    }

    public async Task<IReadOnlyList<DiaPresentable>> MesEnCursoAsync(IdDeAd empleado, CancellationToken ct = default)
    {
        await AcotarAsync(empleado, ct);

        var hoy = CalculadoraDePeriodo.DiaLocal(_reloj.GetUtcNow(), _zona);
        var periodo = CalculadoraDePeriodo.MesDeHoy(_reloj.GetUtcNow(), _zona);
        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);

        return CompositorDeDias.Componer(marcas, _zona, hoy)
            .Select(d => CompositorDeDias.APresentable(d, _zona))
            .ToList();
    }

    public async Task<IReadOnlyList<DiaPresentable>> HistoricoAsync(
        IdDeAd empleado,
        PeriodoMensual periodo,
        CancellationToken ct = default)
    {
        await AcotarAsync(empleado, ct);

        var hoy = CalculadoraDePeriodo.DiaLocal(_reloj.GetUtcNow(), _zona);
        var ventana = CalculadoraDePeriodo.VentanaEnMadrid(periodo, _zona);
        var marcas = await _marcas.DelPeriodoAsync(empleado, ventana.Desde, ventana.Hasta, ct);

        return CompositorDeDias.Componer(marcas, _zona, hoy)
            .Select(d => CompositorDeDias.APresentable(d, _zona))
            .ToList();
    }

    /// <summary>
    /// UC-009. La unica ruta de escritura sobre el fichaje de otra persona.
    ///
    /// Corregir a quien no existe en AD se rechaza ANTES de abrir la unidad de
    /// trabajo: una correccion sobre un identificador sin resolver dejaria un
    /// rastro de un acto sobre nadie, que es lo que NFR-003 existe para impedir
    /// (CR #11). El rechazo ocurre fuera de la transaccion, de modo que no queda
    /// ni la marca ni el registro de correccion.
    /// </summary>
    public async Task<ResultadoDeCorreccion> CorregirAsync(
        IdDeAd empleado,
        CorreccionDeFichaje correccion,
        CancellationToken ct = default)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Rrhh, ct);

        if (!await _existencia.ExisteAsync(empleado, ct))
        {
            throw new EmpleadoNoResueltoException(empleado);
        }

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

    private string HoraLocal(MarcaDeFichaje marca) =>
        CalculadoraDePeriodo.AHoraLocal(marca.InstantePulsacion, _zona).ToString(FormatoDeHora);

    /// <summary>
    /// SS-F-02: la acotacion por dueno se comprueba en la pagina Y en el dominio.
    /// El sujeto de la sesion tiene que ser el empleado del argumento, o el nivel
    /// tiene que ser RRHH. Una peticion construida a mano sobre este contrato no
    /// devuelve marcas ajenas.
    /// </summary>
    private async Task AcotarAsync(IdDeAd empleado, CancellationToken ct)
    {
        await _sesion.ExigirNivelAsync(NivelDePermiso.Empleado, ct);

        var nivel = await _sesion.NivelDePermisoAsync(ct);
        if (nivel >= NivelDePermiso.Rrhh)
        {
            return;
        }

        var sujeto = await _sesion.SujetoActualAsync(ct);
        if (sujeto != empleado)
        {
            throw new AccesoDenegadoException(
                "Un empleado solo puede consultar sus propios fichajes (SS-F-02).");
        }
    }
}

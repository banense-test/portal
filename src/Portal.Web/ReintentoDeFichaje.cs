namespace Portal.Web;

/// <summary>
/// CLS-008 — la cola de reintento del fichaje, fuera del .cshtml.
///
/// Es el mecanismo entero de FR-011 y de AC-005, y existe como unidad con
/// enviador, almacen y reloj INYECTABLES para que una prueba pueda ejercer «red
/// cortada», «POST repetido con la misma clave» y «techo de cinco minutos
/// agotado» sin navegador real y sin red real (CR #5, Implementation Model#F5).
///
/// Las dos propiedades que el requisito fija viven aqui y no en la pagina:
///   - el par (tipo, instante, clave) se congela al pulsar y se reenvia IDENTICO,
///     de modo que la hora registrada es la del clic y no la del ultimo intento
///     (CON-021, ADR-003);
///   - pasados cinco minutos cesa y no escribe nada: el portal no rellena el
///     hueco por su cuenta (CON-022, SS-R-10).
///
/// Lo unico que toca el almacenamiento del navegador es esta cola, y nada mas se
/// copia en local: sin cache del directorio ni de las noticias (FR-012).
/// </summary>
public sealed class ReintentoDeFichaje
{
    /// <summary>El techo de reintento declarado (CON-022).</summary>
    public const int TechoDeReintentoMs = 5 * 60 * 1000;

    private readonly IEnviadorDeFichaje _enviador;
    private readonly TimeProvider _reloj;

    public ReintentoDeFichaje(IEnviadorDeFichaje enviador, TimeProvider reloj)
    {
        _enviador = enviador;
        _reloj = reloj;
    }

    /// <summary>
    /// Sella la pulsacion ANTES de enviar. El instante y la clave no se vuelven a
    /// calcular en ningun reintento: recalcularlos convertiria cada intento en un
    /// acto nuevo y romperia la idempotencia (CON-021, FR-011).
    /// </summary>
    public PulsacionPendiente Sellar(string tipo, DateTimeOffset instantePulsado, Guid clave) =>
        new(
            tipo,
            instantePulsado,
            clave,
            _reloj.GetUtcNow().ToUnixTimeMilliseconds() + TechoDeReintentoMs);

    /// <summary>Si el par sigue dentro de la ventana de reintento de cinco minutos.</summary>
    public bool DentroDelTecho(PulsacionPendiente pulsacion) =>
        _reloj.GetUtcNow().ToUnixTimeMilliseconds() < pulsacion.CaducaEnMs;

    /// <summary>
    /// Reintenta el MISMO par hasta que el enviador confirma o el techo se agota.
    /// Un techo agotado no produce marca: devuelve el cese para que la pagina
    /// remita a RRHH (CON-022).
    /// </summary>
    public async Task<ResultadoDeReintento> EjecutarAsync(
        PulsacionPendiente pulsacion,
        CancellationToken ct = default)
    {
        var intentos = 0;
        var primerIntento = true;

        while (true)
        {
            ct.ThrowIfCancellationRequested();

            if (!primerIntento && !DentroDelTecho(pulsacion))
            {
                return ResultadoDeReintento.Cesion(intentos);
            }

            primerIntento = false;
            intentos++;

            if (await _enviador.EnviarAsync(pulsacion, ct))
            {
                return ResultadoDeReintento.Confirmado(intentos);
            }
        }
    }

    /// <summary>Una pulsacion sellada: el par que se reenvia y su caducidad.</summary>
    public sealed record PulsacionPendiente(
        string Tipo,
        DateTimeOffset InstantePulsado,
        Guid Clave,
        long CaducaEnMs);

    /// <summary>El desenlace del reintento. Confirmado y Cesion no son el mismo estado.</summary>
    public sealed record ResultadoDeReintento(EstadoDelReintento Estado, int Intentos)
    {
        public static ResultadoDeReintento Confirmado(int intentos) =>
            new(EstadoDelReintento.Confirmado, intentos);

        public static ResultadoDeReintento Cesion(int intentos) =>
            new(EstadoDelReintento.TechoAgotado, intentos);

        /// <summary>
        /// Pasados los cinco minutos el portal NO inventa la marca que falta: el
        /// empleado se lo comunica a RRHH (CON-022, SS-R-10).
        /// </summary>
        public string Mensaje => Estado == EstadoDelReintento.Confirmado
            ? "Fichaje registrado."
            : "No se pudo registrar el fichaje. Comunicaselo a RRHH.";
    }

    public enum EstadoDelReintento
    {
        Confirmado = 1,
        TechoAgotado = 2
    }
}

/// <summary>
/// El punto de costura del envio. En la pagina lo implementa un enviador sobre
/// `fetch`; en la prueba, un doble que corta la red N veces y luego confirma.
/// </summary>
public interface IEnviadorDeFichaje
{
    Task<bool> EnviarAsync(ReintentoDeFichaje.PulsacionPendiente pulsacion, CancellationToken ct = default);
}

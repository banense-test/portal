using Portal.Web;
using Xunit;

namespace Portal.Tests;

// ===========================================================================
// CLS-008 ReintentoDeFichaje — FR-011, AC-005, CON-021, CON-022
//
// Las cuatro propiedades de AC-005 se ejercen POR SEPARADO (SS-R-09), sin
// navegador real y sin red real: el enviador y el reloj son dobles.
// ===========================================================================

/// <summary>
/// Caja negra: el escenario de corte de red tal como el requisito lo describe.
/// </summary>
public sealed class ReintentoCajaNegraTests
{
    [Fact]
    public async Task Un_fichaje_pulsado_sin_red_se_registra_al_volver_la_red_sin_duplicarse()
    {
        // AC-005, primera y segunda propiedad: el fichaje no se pierde y no se
        // duplica. El enviador corta la red dos veces y luego confirma; la clave
        // enviada en los tres intentos es la MISMA.
        var reloj = new RelojQueAvanza(new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero));
        var enviador = new EnviadorQueCorta(2, reloj);
        var cola = new ReintentoDeFichaje(enviador, reloj);

        var pulsacion = cola.Sellar("Entrada", new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        var resultado = await cola.EjecutarAsync(pulsacion);

        Assert.Equal(ReintentoDeFichaje.EstadoDelReintento.Confirmado, resultado.Estado);
        Assert.Equal(3, resultado.Intentos);
        Assert.Single(enviador.ClavesEnviadas.Distinct());
        Assert.Equal(3, enviador.ClavesEnviadas.Count);
        Assert.Single(enviador.InstantesEnviados.Distinct());
    }

    [Fact]
    public async Task Pasados_cinco_minutos_cesa_y_no_escribe_ninguna_marca()
    {
        // AC-005, cuarta propiedad y CON-022: pasado el techo el portal no
        // rellena el hueco. La cola remite a RRHH y deja de enviar.
        var reloj = new RelojQueAvanza(new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero));
        var enviador = new EnviadorQueCorta(int.MaxValue, reloj);
        var cola = new ReintentoDeFichaje(enviador, reloj);

        var pulsacion = cola.Sellar("Entrada", new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());
        var resultado = await cola.EjecutarAsync(pulsacion);

        Assert.Equal(ReintentoDeFichaje.EstadoDelReintento.TechoAgotado, resultado.Estado);
        Assert.Contains("RRHH", resultado.Mensaje);
        Assert.False(enviador.SiguioEnviandoTrasElTecho);
    }

    [Fact]
    public async Task El_instante_registrado_es_el_del_clic_y_no_el_del_ultimo_intento()
    {
        // CON-021 y AC-005 tercera propiedad: el par se congela al pulsar. Si el
        // reintento resellara la hora, el rastro registraria algo que no ocurrio.
        var reloj = new RelojQueAvanza(new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero));
        var pulsado = new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero);
        var enviador = new EnviadorQueCorta(3, reloj);
        var cola = new ReintentoDeFichaje(enviador, reloj);

        var pulsacion = cola.Sellar("Entrada", pulsado, Guid.NewGuid());
        await cola.EjecutarAsync(pulsacion);

        Assert.All(enviador.InstantesEnviados, i => Assert.Equal(pulsado, i));
    }
}

/// <summary>Caja blanca: cada rama de la decision se ejerce por separado.</summary>
public sealed class ReintentoCajaBlancaTests
{
    [Fact]
    public async Task Rama_de_exito_al_primer_intento_no_reintenta()
    {
        var reloj = new RelojQueAvanza(new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero));
        var enviador = new EnviadorQueCorta(0, reloj);
        var cola = new ReintentoDeFichaje(enviador, reloj);

        var resultado = await cola.EjecutarAsync(cola.Sellar("Entrada", reloj.GetUtcNow(), Guid.NewGuid()));

        Assert.Equal(ReintentoDeFichaje.EstadoDelReintento.Confirmado, resultado.Estado);
        Assert.Equal(1, resultado.Intentos);
    }

    [Fact]
    public void La_ventana_es_de_cinco_minutos_exactos()
    {
        // Frontera: dentro del techo se reintenta, agotado no.
        var inicio = new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero);
        var reloj = new RelojQueAvanza(inicio);
        var cola = new ReintentoDeFichaje(new EnviadorQueCorta(0, reloj), reloj);
        var pulsacion = cola.Sellar("Entrada", inicio, Guid.NewGuid());

        reloj.Mover(inicio.AddMilliseconds(ReintentoDeFichaje.TechoDeReintentoMs - 1));
        Assert.True(cola.DentroDelTecho(pulsacion));

        reloj.Mover(inicio.AddMilliseconds(ReintentoDeFichaje.TechoDeReintentoMs));
        Assert.False(cola.DentroDelTecho(pulsacion));
    }
}

internal sealed class RelojQueAvanza : TimeProvider
{
    private DateTimeOffset _ahora;

    public RelojQueAvanza(DateTimeOffset ahora) => _ahora = ahora;

    public override DateTimeOffset GetUtcNow() => _ahora;

    public void Mover(DateTimeOffset nuevo) => _ahora = nuevo;

    /// <summary>Cada reintento consume 30 s: es el intervalo de la cola.</summary>
    public void Avanzar() => _ahora = _ahora.AddSeconds(30);
}

internal sealed class EnviadorQueCorta : IEnviadorDeFichaje
{
    private readonly int _cortes;
    private readonly RelojQueAvanza _reloj;

    public EnviadorQueCorta(int cortes, RelojQueAvanza reloj)
    {
        _cortes = cortes;
        _reloj = reloj;
    }

    public List<Guid> ClavesEnviadas { get; } = [];

    public List<DateTimeOffset> InstantesEnviados { get; } = [];

    public bool SiguioEnviandoTrasElTecho => _intentos > 0 && _agotado;

    private int _intentos;

    private bool _agotado;

    public Task<bool> EnviarAsync(ReintentoDeFichaje.PulsacionPendiente pulsacion, CancellationToken ct = default)
    {
        ClavesEnviadas.Add(pulsacion.Clave);
        InstantesEnviados.Add(pulsacion.InstantePulsado);

        _intentos++;

        if (_intentos > _cortes)
        {
            return Task.FromResult(true);
        }

        // La red sigue cortada: el reloj avanza para que el techo sea alcanzable
        // sin dormir. Si el techo se agota, se anota y se deja de enviar.
        _reloj.Avanzar();
        if (_reloj.GetUtcNow().ToUnixTimeMilliseconds() >= pulsacion.CaducaEnMs)
        {
            _agotado = true;
        }

        return Task.FromResult(false);
    }
}

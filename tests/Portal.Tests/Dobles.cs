using Portal.Audit;
using Portal.Clockings;
using Portal.Contracts;
using Portal.Directory;
using Portal.Identity;
using Portal.Persistence;

namespace Portal.Tests;

// ---------------------------------------------------------------------------
// Sustitutos de CON-014: la sesion, el reloj y el directorio se controlan desde
// la prueba. Ninguno toca un sistema real.
// ---------------------------------------------------------------------------

internal sealed class SesionFalsa : ISesionDeUsuario
{
    public SesionFalsa(NivelDePermiso nivel = NivelDePermiso.Empleado, string sujeto = "emp-001")
    {
        Nivel = nivel;
        Sujeto = sujeto;
    }

    public NivelDePermiso Nivel { get; set; }

    public string Sujeto { get; set; }

    public Task<IdDeAd> SujetoActualAsync(CancellationToken ct = default) => Task.FromResult(IdDeAd.Desde(Sujeto));

    public Task<NivelDePermiso> NivelDePermisoAsync(CancellationToken ct = default) => Task.FromResult(Nivel);

    public Task ExigirNivelAsync(NivelDePermiso nivel, CancellationToken ct = default)
    {
        if (Nivel < nivel)
        {
            throw new AccesoDenegadoException(nivel);
        }

        return Task.CompletedTask;
    }
}

/// <summary>Un reloj fijo: la prueba no depende de la hora real del runner.</summary>
internal sealed class RelojFijo : TimeProvider
{
    private DateTimeOffset _ahora;

    public RelojFijo(DateTimeOffset ahora) => _ahora = ahora;

    public override DateTimeOffset GetUtcNow() => _ahora;

    public void Mover(DateTimeOffset nuevo) => _ahora = nuevo;
}

/// <summary>
/// El directorio sustituto: trae puesto y extension vacios desde la primera
/// ejecucion, que es como R001 aparece del lado del equipo antes de aparecer con
/// datos reales (SS-S-06, CON-014).
///
/// LeerAsync responde con las entradas cuyo identificador se pregunta: es la
/// operacion que CR #7 y CR #11 necesitan para rechazar un identificador ausente
/// de AD.
/// </summary>
internal sealed class DirectorioSustituto : IAtributosDeDirectorio
{
    private readonly IReadOnlyList<AtributosDeAd> _entradas;
    private readonly bool _cae;

    public DirectorioSustituto(IReadOnlyList<AtributosDeAd> entradas, bool cae = false)
    {
        _entradas = entradas;
        _cae = cae;
    }

    public Task<IReadOnlyList<AtributosDeAd>> LeerAsync(
        IReadOnlyCollection<IdDeAd> empleados,
        CancellationToken ct = default)
    {
        var buscados = empleados.ToHashSet();

        IReadOnlyList<AtributosDeAd> encontrados = _entradas
            .Where(e => buscados.Contains(e.Identificador))
            .ToList();

        return Task.FromResult(encontrados);
    }

    public Task<IReadOnlyList<AtributosDeAd>> BuscarAsync(CriterioDeBusqueda criterio, CancellationToken ct = default)
    {
        if (_cae)
        {
            throw new InvalidOperationException("El directorio no responde.");
        }

        return Task.FromResult(_entradas);
    }
}

/// <summary>Un rastro que falla: es el unico modo de verificar el rollback de SS-R-08.</summary>
internal sealed class AuditoriaQueFalla : IRegistroDeAuditoria
{
    public Task RegistrarAccionAsync(AccionAuditada accion, CancellationToken ct = default) =>
        throw new InvalidOperationException("El rastro no se pudo escribir.");

    public Task RegistrarCorreccionDeFichajeAsync(DatosDeCorreccionAuditada correccion, CancellationToken ct = default) =>
        throw new InvalidOperationException("El rastro no se pudo escribir.");
}

/// <summary>Los dobles de una prueba, montados sobre un almacen vacio.</summary>
internal sealed class Arnés
{
    /// <summary>
    /// Las tres personas que el arnes conoce por defecto. Puesto y extension van
    /// vacios a proposito: es como R001 aparece del lado del equipo desde la
    /// primera ejecucion (SS-S-06, CON-014).
    /// </summary>
    public static IReadOnlyList<AtributosDeAd> DirectorioPorDefecto { get; } =
    [
        new(IdDeAd.Desde("emp-001"), "Miguel Torres", null, "Engineering", "Havana", "m.torres@cubacorp.cu", null),
        new(IdDeAd.Desde("emp-002"), "Laura Gomez", "Directora de RRHH", "RRHH", "Havana", "l.gomez@cubacorp.cu", "1201"),
        new(IdDeAd.Desde("emp-rrhh"), "Cuenta de RRHH", null, "RRHH", "Havana", null, null)
    ];

    public Arnés(
        NivelDePermiso nivel = NivelDePermiso.Empleado,
        string sujeto = "emp-001",
        DateTimeOffset? ahora = null,
        IRegistroDeAuditoria? auditoria = null,
        IAtributosDeDirectorio? directorio = null)
    {
        Almacen = new AlmacenDelPortal();
        Sesion = new SesionFalsa(nivel, sujeto);
        Reloj = new RelojFijo(ahora ?? new DateTimeOffset(2026, 6, 18, 6, 0, 0, TimeSpan.Zero));
        Zona = ZonaDeMadrid.Resolver();

        var atributos = directorio ?? new DirectorioSustituto(DirectorioPorDefecto);
        var rastro = auditoria ?? new ServicioDeAuditoria(Almacen, Sesion, Reloj);

        Fichajes = new ServicioDeFichajes(Almacen, Almacen, rastro, Sesion, new ExistenciaDeEmpleadoEnDirectorio(atributos), Reloj, Zona);
        Directorio = new ServicioDeDirectorio(Almacen, Almacen, atributos, rastro, Sesion);
    }

    /// <summary>El constructor de siete argumentos de ServicioDeFichajes, expuesto para las pruebas de doble del puerto INT-012.</summary>
    internal static ServicioDeFichajes FichajesCon(
        AlmacenDelPortal almacen,
        SesionFalsa sesion,
        IRegistroDeAuditoria rastro,
        IExistenciaDeEmpleado existencia,
        TimeProvider reloj,
        TimeZoneInfo zona) =>
        new(almacen, almacen, rastro, sesion, existencia, reloj, zona);

    public AlmacenDelPortal Almacen { get; }

    public SesionFalsa Sesion { get; }

    public RelojFijo Reloj { get; }

    public TimeZoneInfo Zona { get; }

    public ServicioDeFichajes Fichajes { get; }

    public ServicioDeDirectorio Directorio { get; }

    public static IdDeAd Empleado(string id = "emp-001") => IdDeAd.Desde(id);
}

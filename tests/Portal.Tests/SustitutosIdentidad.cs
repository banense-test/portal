using Portal.Identidad;
using System.Security.Claims;

namespace Portal.Tests;

/// <summary>
/// CLS-018 SustitutoOIDC (CON-027): emisor OIDC de prueba controlado por el
/// equipo. Implementa INT-001 fabricando sesiones con y sin el grupo HR
/// (CON-026) — jamás contra el Keycloak real.
/// </summary>
public sealed class SustitutoOidc : IContextoIdentidad
{
    private readonly SesionAutenticada _sesion;

    private SustitutoOidc(SesionAutenticada sesion) => _sesion = sesion;

    public static SustitutoOidc Empleado(string sam = " empleado01") =>
        new(new SesionAutenticada(sam.Trim(), "Empleado Uno", MiembroGrupoHr: false));

    public static SustitutoOidc PersonalRRHH(string sam = "rrhh01") =>
        new(new SesionAutenticada(sam, "RRHH Uno", MiembroGrupoHr: true));

    public SesionAutenticada ObtenerSesion() => _sesion;
    public bool IsGrupoHR() => _sesion.MiembroGrupoHr;
    public string GetSAMAccountName() => _sesion.SamAccountName;

    /// <summary>El principal de claims que fabricaría el middleware OIDC real
    /// (CON-20) — útil para probar ContextoIdentidad contra claims reales.</summary>
    public static ClaimsPrincipal PrincipalDe(SesionAutenticada sesion)
    {
        var identidad = new ClaimsIdentity(
            authenticationType: " OIDC-test",
            nameType: "sAMAccountName",
            roleType: "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
        identidad.AddClaim(new Claim("sAMAccountName", sesion.SamAccountName));
        identidad.AddClaim(new Claim("name", sesion.NombreCompleto));
        if (sesion.MiembroGrupoHr)
            identidad.AddClaim(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "HR"));
        return new ClaimsPrincipal(identidad);
    }
}

/// <summary>
/// CLS-018 SustitutoLDAP (CON-027): directorio de prueba con los atributos
/// declarados, incluidas entradas con el puesto o la extensión VACÍOS
/// (R001, CON-027). Implementa INT-002 — jamás contra el AD real.
/// </summary>
public sealed class SustitutoLdap : ILecturaLdapDirectorio
{
    private readonly List<TarjetaDirectorio> _personas;

    public SustitutoLdap(params TarjetaDirectorio[] personas)
    {
        _personas = [.. personas];
    }

    /// <summary>Plantel de prueba declarado por CON-027: entradas completas y
    /// con huecos (R001) en las tres oficinas (CON-014).</summary>
    public static SustitutoLdap PlantelConHuecos() => new(
        new TarjetaDirectorio("empleado01", "Ana Álvarez", "Analista", "IT", "Madrid", "ana@cubacorp.local", "1101"),
        new TarjetaDirectorio("empleado02", "Bruno Báez", null, "IT", "Madrid", "bruno@cubacorp.local", "1102"),   // puesto vacío (R001)
        new TarjetaDirectorio("empleado03", "Carla Cruz", "Contable", "Finanzas", "Barcelona", "carla@cubacorp.local", null), // extensión vacía (R001)
        new TarjetaDirectorio("rrhh01", "Diana Duarte", "Directora RRHH", "RRHH", "Madrid", "diana@cubacorp.local", "2101"));

    public IReadOnlyList<TarjetaDirectorio> BuscarEmpleados(FiltrosDirectorio filtros)
    {
        IEnumerable<TarjetaDirectorio> consulta = _personas;

        if (!string.IsNullOrWhiteSpace(filtros.NombreContiene))
            consulta = consulta.Where(p => p.Nombre?.Contains(filtros.NombreContiene, StringComparison.OrdinalIgnoreCase) == true);
        if (!string.IsNullOrWhiteSpace(filtros.Departamento))
            consulta = consulta.Where(p => string.Equals(p.Departamento, filtros.Departamento, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(filtros.Oficina))
            consulta = consulta.Where(p => string.Equals(p.Oficina, filtros.Oficina, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(filtros.ExtensionExacta))
            consulta = consulta.Where(p => string.Equals(p.TelefonoExtension, filtros.ExtensionExacta, StringComparison.Ordinal));

        return [.. consulta];
    }

    public string GetFullName(string sAMAccountName) =>
        _personas.FirstOrDefault(p => p.SamAccountName == sAMAccountName)?.Nombre ?? string.Empty;
}

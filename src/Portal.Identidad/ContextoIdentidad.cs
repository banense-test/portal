using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Portal.Identidad;

/// <summary>
/// CLS-016 ContextoIdentidad (mecanismo COMP-005). Implementa INT-001 leyendo
/// la identidad del HttpContext autenticado por el middleware OIDC del host
/// (CON-020). Los roles se leen de claims (CON-026): la pertenencia al grupo
/// HR de AD llega federada por Keycloak — sin matriz de roles, sin pantalla
/// de permisos. No consulta AD sincrónicamente (camino corto de NFR-001).
/// </summary>
public sealed class ContextoIdentidad(IHttpContextAccessor accessor) : IContextoIdentidad
{
    /// <summary>Claim de pertenencia al rol federado del grupo HR (CON-026).
    /// El nombre del rol viaja en configuración — jamás en código (CON-027).</summary>
    public const string TipoClaimRol = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

    public SesionAutenticada ObtenerSesion()
    {
        var user = RequiereUsuario();
        return new SesionAutenticada(
            SamAccountName: RequiereSAM(user),
            NombreCompleto: RequiereNombre(user),
            MiembroGrupoHr: IsGrupoHR());
    }

    public bool IsGrupoHR()
    {
        var user = RequiereUsuario();
        var rol = RoleClaimGrupoHr();
        return rol is not null && user.IsInRole(rol);
    }

    public string GetSAMAccountName() => RequiereSAM(RequiereUsuario());

    private ClaimsPrincipal RequiereUsuario() =>
        accessor.HttpContext?.User
            ?? throw new InvalidOperationException("Contexto HTTP ausente: el mecanismo exige pipeline de peticiones.");

    private static string RequiereSAM(ClaimsPrincipal user) =>
        user.FindFirstValue("sAMAccountName")
            ?? user.Identity?.Name
            ?? throw new InvalidOperationException("Sesión sin sAMAccountName en claims: token no validado por OIDC (CON-020).");

    private static string RequiereNombre(ClaimsPrincipal user) =>
        user.FindFirstValue("name") ?? string.Empty;

    /// <summary>El nombre del rol del grupo HR se lee de configuración en cada
    /// evaluación (CON-027): valores reales solo en el despliegue de Infraestructura.</summary>
    private string? RoleClaimGrupoHr() =>
        accessor.HttpContext?.RequestServices?.GetRequiredService<IConfiguration>()[OpcionesOidc.Seccion + ":RoleGrupoHR"];
}

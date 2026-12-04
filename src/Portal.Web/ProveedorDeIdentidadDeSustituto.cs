using Portal.Identity;

namespace Portal.Web;

/// <summary>
/// El proveedor de identidad del sustituto mientras el emisor OIDC de prueba no
/// este montado (CON-014).
///
/// Existe para que el portal arranque y se recorra de punta a punta sin el
/// Keycloak real: el equipo construye y prueba contra sustitutos que controla, y
/// la validacion contra el proveedor real la hacen personas de Infraestructura y
/// RRHH (CON-015).
///
/// Es el UNICO sitio que cambia cuando entra el manejador OIDC: el resto del
/// portal habla con ISesionDeUsuario y no ve la diferencia. Los grupos llegan por
/// la reclamacion que la configuracion nombra, de modo que una divergencia con el
/// proveedor real se corrige en Oidc:ReclamacionDeGrupos y en ningun otro sitio
/// (R004).
///
/// La declaracion del espacio de nombres es explicita porque Program.cs usa
/// instrucciones de nivel superior y no hay una clase Program en cuyo espacio de
/// nombres colgar este tipo.
/// </summary>
public sealed class ProveedorDeIdentidadDeSustituto : IProveedorDeIdentidad
{
    private readonly IHttpContextAccessor _contexto;

    public ProveedorDeIdentidadDeSustituto(IHttpContextAccessor contexto) => _contexto = contexto;

    public Task<string?> SujetoAsync(CancellationToken ct = default)
    {
        var cabecera = _contexto.HttpContext?.Request.Headers["X-Sustituto-Sujeto"].ToString();
        return Task.FromResult<string?>(string.IsNullOrWhiteSpace(cabecera) ? "emp-001" : cabecera);
    }

    public Task<IReadOnlyCollection<string>> GruposAsync(string reclamacion, CancellationToken ct = default)
    {
        var cabecera = _contexto.HttpContext?.Request.Headers["X-Sustituto-Grupos"].ToString();
        IReadOnlyCollection<string> grupos = string.IsNullOrWhiteSpace(cabecera)
            ? Array.Empty<string>()
            : cabecera.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return Task.FromResult(grupos);
    }
}

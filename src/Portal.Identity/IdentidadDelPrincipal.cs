using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Portal.Contracts;

namespace Portal.Identity;

/// <summary>
/// CLS-009 / INT-001 — la identidad que el manejador OIDC dejo en el contexto.
///
/// Lee el SUJETO y los GRUPOS del principal ya validado por el manejador: la
/// validacion del token (firma contra el JWKS del emisor, emisor, audiencia y
/// caducidad) ocurre antes, en el middleware, y no se sustituye nunca (ADR-007).
///
/// Es el unico modulo que lee un claim del token (regla 2 del SAD). Ningun valor
/// que el cliente pueda escribir resuelve un nivel de permiso: ni cabecera, ni
/// parametro de query, ni cookie, ni campo de formulario. La prueba lo comprueba
/// ENVIANDO la cabecera delatora y exigiendo nivel empleado, porque buscar el
/// nombre en el codigo no distingue el mecanismo del residuo.
/// </summary>
public sealed class IdentidadDelPrincipal : IProveedorDeIdentidad
{
    private const string ReclamacionDeSujeto = "sub";

    private readonly IHttpContextAccessor _acceso;

    public IdentidadDelPrincipal(IHttpContextAccessor acceso)
    {
        _acceso = acceso;
    }

    public Task<string?> SujetoAsync(CancellationToken ct = default)
    {
        var principal = _acceso.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            // Sin token validado no hay sujeto: «sin claim» no es «sin
            // autenticacion», y el nivel se deriva DESPUES de validar (ADR-007).
            return Task.FromResult<string?>(null);
        }

        var sujeto = principal.FindFirst(ReclamacionDeSujeto)?.Value
            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Task.FromResult(sujeto);
    }

    public Task<IReadOnlyCollection<string>> GruposAsync(string reclamacion, CancellationToken ct = default)
    {
        var principal = _acceso.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return Task.FromResult<IReadOnlyCollection<string>>(Array.Empty<string>());
        }

        IReadOnlyCollection<string> grupos = principal
            .FindAll(reclamacion)
            .Select(c => c.Value)
            .ToArray();

        return Task.FromResult(grupos);
    }
}

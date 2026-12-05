using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Portal.Identity;

/// <summary>
/// El registro del mecanismo de identidad federada, dentro del unico modulo que
/// referencia el paquete OIDC (regla 2 del SAD, ADR-007).
///
/// Lo que se sustituye es el EMISOR —Oidc:Authority—, no el validador. La
/// validacion del token (firma contra el JWKS del emisor, emisor, audiencia y
/// caducidad) la hace el manejador y ninguna linea de codigo la omite ni ninguna
/// configuracion la desactiva. Por eso no hay ninguna clase del portal que «haga
/// de usuario», y por eso el arranque falla si falta un valor.
///
/// La audiencia se valida contra Oidc:ClientId y no contra cualquier cliente del
/// realm (CR #4, Implementation Model#F12): sin esa comprobacion un token
/// emitido para otro cliente del mismo emisor eleva el nivel de RRHH, porque el
/// nivel sale de un claim del token.
///
/// MapInboundClaims = false conserva el nombre literal de la reclamacion: el
/// grupo se lee como «groups» y el sujeto como «sub», que es lo que la
/// configuracion nombra. Sin esto, la reclamacion se renombra y R004 dejaria de
/// corregirse por configuracion.
/// </summary>
public static class ServicioDeIdentidad
{
    public static IServiceCollection AgregarIdentidadDelPortal(
        this IServiceCollection servicios,
        ConfiguracionDeOidc configuracion)
    {
        configuracion.Validar();

        servicios.AddAuthentication(opciones =>
        {
            opciones.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            opciones.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
        })
        .AddCookie()
        .AddOpenIdConnect(opciones =>
        {
            opciones.Authority = configuracion.Authority;
            opciones.ClientId = configuracion.ClientId;
            opciones.ClientSecret = configuracion.ClientSecret;
            opciones.CallbackPath = new PathString(new Uri(configuracion.RedirectUri).AbsolutePath);

            opciones.ResponseType = "code";
            opciones.UsePkce = true;
            opciones.SaveTokens = false;
            opciones.GetClaimsFromUserInfoEndpoint = true;

            // La reclamacion conserva su nombre: es lo que permite corregir una
            // diferencia de forma con el proveedor real por configuracion (R004).
            opciones.MapInboundClaims = false;

            opciones.TokenValidationParameters.ValidateIssuer = true;
            // El cliente del portal y ningun otro del realm: ValidAudience es el
            // ClientId y no una lista vacia (CR #4, F12).
            opciones.TokenValidationParameters.ValidateAudience = true;
            opciones.TokenValidationParameters.ValidAudience = configuracion.ClientId;
            opciones.TokenValidationParameters.ValidateLifetime = true;
            opciones.TokenValidationParameters.NameClaimType = "sub";
            opciones.TokenValidationParameters.RoleClaimType = configuracion.ReclamacionDeGrupos;
        });

        servicios.AddAuthorization();

        return servicios;
    }
}

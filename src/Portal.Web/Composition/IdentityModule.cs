using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Identity;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of COMP-008 Identity and Authorisation (INT-007) and the SS-01 corporate SSO:
/// the portal is an OIDC client of the existing Keycloak (NFR-004). The issuer, client id
/// and client secret are placeholder values bound from configuration — Infrastructure writes
/// the real ones at deployment (CON-017). Keycloak is not installed or configured here.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var options = configuration.GetSection("Portal:Identity").Get<PortalIdentityOptions>() ?? new PortalIdentityOptions();
        services.TryAddSingleton(options);
        services.TryAddSingleton<IAuthorisation, PortalAuthorizer>();

        services
            .AddAuthentication(authentication =>
            {
                authentication.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                authentication.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie()
            .AddOpenIdConnect(openIdConnect =>
            {
                openIdConnect.Authority = options.Issuer;
                openIdConnect.ClientId = options.ClientId;
                openIdConnect.ClientSecret = options.ClientSecret;
                openIdConnect.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                openIdConnect.ResponseType = "code";
                openIdConnect.UsePkce = true;
                openIdConnect.SaveTokens = false;
                openIdConnect.GetClaimsFromUserInfoEndpoint = true;
                openIdConnect.MapInboundClaims = false;
                openIdConnect.TokenValidationParameters.NameClaimType = options.AccountClaimType;
            });

        services.AddAuthorization();

        return services;
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portal.Api.Identity;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of COMP-008 Identity and Authorisation (INT-007). OIDC client settings and
/// the HR AD-group claim value are placeholders bound from configuration (CON-017).
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton(configuration.GetSection("Portal:Identity").Get<PortalIdentityOptions>() ?? new PortalIdentityOptions());
        services.AddSingleton<IAuthorisation, PortalAuthorizer>();

        return services;
    }
}

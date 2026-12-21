using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Category;
using Portal.Api.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of the Directory subsystem: COMP-010 AD Directory Gateway (INT-009),
/// COMP-006 Directory Search (INT-005) and the read side of COMP-007 (INT-006).
/// LDAP settings are placeholders bound from configuration (CON-017).
/// </summary>
public static class DirectoryModule
{
    public static IServiceCollection AddDirectoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton(
            configuration.GetSection("Portal:Ldap").Get<LdapDirectoryOptions>() ?? new LdapDirectoryOptions());
        services.TryAddSingleton(
            configuration.GetSection("Portal:Store").Get<PortalStoreOptions>() ?? new PortalStoreOptions());

        services.TryAddSingleton<IADDirectoryRead, LdapDirectoryGateway>();
        services.TryAddSingleton<ICategoryRepository, NpgsqlCategoryRepository>();
        services.TryAddSingleton<ICategoryRegistry, WorkerCategoryService>();
        services.TryAddSingleton<IDirectorySearch, DirectorySearchService>();

        return services;
    }
}

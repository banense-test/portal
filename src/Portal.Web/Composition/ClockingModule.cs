using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Clocking;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of the Clocking subsystem: COMP-002 Clocking Service (INT-001) over the
/// clocking record family of COMP-011 Portal Data Store (INT-010). The store options and
/// the repository are shared with the Directory and Export modules and are registered
/// once through TryAddSingleton.
/// </summary>
public static class ClockingModule
{
    public static IServiceCollection AddClockingModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton(
            configuration.GetSection("Portal:Store").Get<PortalStoreOptions>() ?? new PortalStoreOptions());

        services.TryAddSingleton<IClockingRepository, NpgsqlClockingRepository>();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IClocking, ClockingService>();
        services.TryAddSingleton<ClockingPressHandler>();

        return services;
    }
}

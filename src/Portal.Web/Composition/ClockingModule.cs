using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portal.Api.Clocking;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of the Clocking subsystem: COMP-002 Clocking Service (INT-001) over the
/// clocking record family of COMP-011 Portal Data Store (INT-010).
/// </summary>
public static class ClockingModule
{
    public static IServiceCollection AddClockingModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton(configuration.GetSection("Portal:Store").Get<PortalStoreOptions>() ?? new PortalStoreOptions());

        services.AddSingleton<IClockingRepository, NpgsqlClockingRepository>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClocking, ClockingService>();
        services.AddSingleton<ClockingPressHandler>();

        return services;
    }
}

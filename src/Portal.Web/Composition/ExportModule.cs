using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Export;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of COMP-004 Clocking Report Export (INT-003, CLS-015) and the clocking record
/// family of CLS-027 PortalStore it reads (IClockingRepository, TBL-001). The category join
/// (INT-006) and the AD name read (INT-009) are registered by the Directory module; the
/// store options and the repository are shared and registered once through TryAddSingleton.
/// </summary>
public static class ExportModule
{
    public static IServiceCollection AddExportModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton(
            configuration.GetSection("Portal:Store").Get<PortalStoreOptions>() ?? new PortalStoreOptions());
        services.TryAddSingleton<IClockingRepository, NpgsqlClockingRepository>();
        services.TryAddSingleton<IClockingExport, ClockingReportExporter>();

        return services;
    }
}

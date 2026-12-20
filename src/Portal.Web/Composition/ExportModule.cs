using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portal.Api.Export;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of COMP-004 Clocking Report Export (INT-003, CLS-015) and the clocking record
/// family of CLS-027 PortalStore it reads (IClockingRepository, TBL-001). The category join
/// (INT-006) and the AD name read (INT-009) are registered by the Directory module.
/// </summary>
public static class ExportModule
{
    public static IServiceCollection AddExportModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IClockingRepository, NpgsqlClockingRepository>();
        services.AddSingleton<IClockingExport, ClockingReportExporter>();

        return services;
    }
}

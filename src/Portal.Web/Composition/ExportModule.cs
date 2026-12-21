using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Export;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of COMP-004 Clocking Report Export (INT-003, CLS-015). The clocking record
/// family it reads (IClockingRepository, TBL-001) is bound once by ClockingModule — the
/// module of the component that owns the clocking write path — and the category join
/// (INT-006) and the AD name read (INT-009) by DirectoryModule; this module binds only the
/// export component (CONTRIBUTING §3, Composition root).
/// </summary>
public static class ExportModule
{
    public static IServiceCollection AddExportModule(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton<IClockingExport, ClockingReportExporter>();

        return services;
    }
}

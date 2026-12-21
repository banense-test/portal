using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Portal.Api.Clocking;
using Portal.Domain.Clocking;
using Portal.Infrastructure.Persistence;

namespace Portal.Web.Composition;

/// <summary>
/// Composition of the Clocking subsystem: COMP-002 Clocking Service (INT-001) over the
/// clocking record family of COMP-011 Portal Data Store (INT-010). The store options and
/// the repository are shared with the Directory and Export modules and are registered
/// once through TryAddSingleton.
///
/// The clocking POST endpoint is mapped here, in the module of the component that owns it:
/// the host file Program.cs calls the module extensions and nothing else (Implementation
/// Model#F7, Software Architecture Document - Composition root).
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

    /// <summary>
    /// The clocking POST of COMP-002 (INT-001). The account comes from the session (CON-009).
    /// The body is parsed by ClockingPressHandler.TryParseRequest and the caller is resolved
    /// by the handler through INT-007; this extension only carries the two HTTP answers.
    /// </summary>
    public static WebApplication MapClockingEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapPost("/api/clocking/press", async (HttpContext http, ClockingPressHandler handler, CancellationToken cancellationToken) =>
        {
            using var reader = new StreamReader(http.Request.Body);
            var body = await reader.ReadToEndAsync(cancellationToken);

            if (!ClockingPressHandler.TryParseRequest(body, out var request, out var parseError))
            {
                return Results.BadRequest(new { error = parseError });
            }

            try
            {
                var outcome = await handler.HandleAsync(http.User, request!, cancellationToken);
                return Results.Ok(new
                {
                    recordedAtUtc = outcome.Recorded!.PressedAtUtc,
                    calendarDate = outcome.Recorded.CalendarDate,
                    wasDuplicate = outcome.Recorded.WasDuplicate
                });
            }
            catch (ClockingRuleViolationException violation)
            {
                return Results.Json(new { error = violation.Message }, statusCode: StatusCodes.Status409Conflict);
            }
        }).RequireAuthorization();

        return app;
    }
}

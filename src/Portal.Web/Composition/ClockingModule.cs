using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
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
    /// The body is parsed, the caller is resolved through INT-007 and every typed refusal is
    /// translated inside ClockingPressHandler.AnswerAsync (400, 401 SS-01, 409 CON-001, 200);
    /// this extension carries the route and the two HTTP answers only.
    /// </summary>
    public static WebApplication MapClockingEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapPost("/api/clocking/press", async (HttpContext http, ClockingPressHandler handler, CancellationToken cancellationToken) =>
        {
            using var reader = new StreamReader(http.Request.Body);
            var body = await reader.ReadToEndAsync(cancellationToken);

            var answer = await handler.AnswerAsync(http.User, body, cancellationToken);

            if (answer.Recorded is { } recorded)
            {
                return Results.Ok(new
                {
                    recordedAtUtc = recorded.PressedAtUtc,
                    calendarDate = recorded.CalendarDate,
                    wasDuplicate = recorded.WasDuplicate
                });
            }

            return Results.Json(new { error = answer.Error }, statusCode: answer.StatusCode);
        }).RequireAuthorization();

        return app;
    }
}

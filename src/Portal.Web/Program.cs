using Microsoft.AspNetCore.Authorization;
using Portal.Api.Clocking;
using Portal.Domain.Clocking;
using Portal.Web.Composition;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddDirectoryModule(builder.Configuration);
builder.Services.AddClockingModule(builder.Configuration);
builder.Services.AddExportModule(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages().RequireAuthorization();

// The clocking POST of COMP-002 (INT-001). The account comes from the session (CON-009).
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

app.Run();

public partial class Program
{
}

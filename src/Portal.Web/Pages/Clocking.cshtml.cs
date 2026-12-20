using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Clocking;
using Portal.Api.Identity;
using Portal.Domain.Clocking;

namespace Portal.Web.Pages;

/// <summary>One row of the caller's own current-month history (FR-001), times in Europe/Madrid (CON-008).</summary>
public sealed record ClockingHistoryRow(DateOnly CalendarDate, string Kind, string TimeLocal);

/// <summary>
/// CLS-002 ClockingView — the clocking page. Renders the one button matching the employee's
/// status (FR-001, CON-001) and the caller's own current-month history. Reaches the
/// application layer only through INT-001 (Clocking) and INT-007 (Authorisation).
/// </summary>
public class ClockingModel : PageModel
{
    private readonly IClocking _clocking;
    private readonly IAuthorisation _authorisation;
    private readonly TimeProvider _time;

    public ClockingModel(IClocking clocking, IAuthorisation authorisation, TimeProvider? timeProvider = null)
    {
        _clocking = clocking ?? throw new ArgumentNullException(nameof(clocking));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
        _time = timeProvider ?? TimeProvider.System;
    }

    public Caller? Caller { get; private set; }

    public ClockingStatus Status { get; private set; } = new();

    public IReadOnlyList<ClockingHistoryRow> History { get; private set; } = Array.Empty<ClockingHistoryRow>();

    /// <summary>Clock In, Clock Out, or null when today's pair is already complete (CON-001).</summary>
    public string? ButtonLabel { get; private set; }

    public string? ButtonKind { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(User, cancellationToken);

    public async Task LoadAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        Caller = await _authorisation.ResolveCallerAsync(principal, cancellationToken).ConfigureAwait(false);

        Status = await _clocking.TodayStatusAsync(Caller.SamAccountName, cancellationToken).ConfigureAwait(false);

        if (Status.ClockInAtUtc is null)
        {
            ButtonLabel = "Clock In";
            ButtonKind = ClockingKindList.ToStoredValue(ClockingKind.ClockIn);
        }
        else if (Status.ClockOutAtUtc is null)
        {
            ButtonLabel = "Clock Out";
            ButtonKind = ClockingKindList.ToStoredValue(ClockingKind.ClockOut);
        }
        else
        {
            ButtonLabel = null;
            ButtonKind = null;
        }

        var today = ClockingDay.ResolveCalendarDate(_time.GetUtcNow());
        var month = await _clocking
            .CurrentMonthHistoryAsync(Caller.SamAccountName, today.Year, today.Month, cancellationToken)
            .ConfigureAwait(false);

        History = month
            .Where(row => !row.IsCorrection || true) // the month's clockings, including any HR correction
            .Select(row => new ClockingHistoryRow(
                row.CalendarDate,
                row.Kind == ClockingKind.ClockIn ? "Clock In" : "Clock Out",
                ClockingDay.ToMadrid(row.PressedAtUtc).ToString("HH:mm", CultureInfo.InvariantCulture)))
            .ToList();
    }
}

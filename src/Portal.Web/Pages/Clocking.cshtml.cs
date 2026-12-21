using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Clocking;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Infrastructure.AdDirectory;

namespace Portal.Web.Pages;

/// <summary>One row of the caller's own current-month history (FR-001), times in Europe/Madrid (CON-008).</summary>
public sealed record ClockingHistoryRow(DateOnly CalendarDate, string Kind, string TimeLocal);

/// <summary>
/// CLS-002 ClockingView — the landing clocking view. Renders the one button matching the
/// employee's status (FR-001, CON-001) and the caller's own current-month history, including
/// any HR correction. For the HR Administrator it carries the Export CSV control of UC-009
/// (INT-003) with its two inline refusals — a month that is not a calendar month (UC-009 A8)
/// and a directory that cannot be read (UC-009 A7). The session-expired refusal (SS-01) is an
/// inline state of this view: nothing is read and nothing is written.
/// </summary>
public class ClockingModel : PageModel
{
    private readonly IClocking _clocking;
    private readonly IAuthorisation _authorisation;
    private readonly IClockingExport _export;
    private readonly TimeProvider _time;

    public ClockingModel(
        IClocking clocking, IAuthorisation authorisation, IClockingExport export, TimeProvider? timeProvider = null)
    {
        _clocking = clocking ?? throw new ArgumentNullException(nameof(clocking));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
        _export = export ?? throw new ArgumentNullException(nameof(export));
        _time = timeProvider ?? TimeProvider.System;
    }

    public Caller? Caller { get; private set; }

    public ClockingStatus Status { get; private set; } = new();

    public IReadOnlyList<ClockingHistoryRow> History { get; private set; } = Array.Empty<ClockingHistoryRow>();

    /// <summary>Clock In, Clock Out, or null when today's pair is already complete (CON-001).</summary>
    public string? ButtonLabel { get; private set; }

    public string? ButtonKind { get; private set; }

    /// <summary>SS-01: the session carries no authenticated AD account — re-authenticate, nothing rendered.</summary>
    public bool SessionExpired { get; private set; }

    /// <summary>SS-02: the Export CSV control is for the HR AD group only.</summary>
    public bool ExportRefused { get; private set; }

    /// <summary>UC-009 A8: the month is not a calendar month — nothing is read, no file is produced.</summary>
    public bool MonthRefused { get; private set; }

    /// <summary>UC-009 A7: the directory could not be read — no partial file is produced.</summary>
    public bool NoConnection { get; private set; }

    /// <summary>NFR-005: the HR-only controls render for the HR AD group only.</summary>
    public bool IsHrAdministrator => Caller?.IsHrAdministrator == true;

    [BindProperty(SupportsGet = true)] public int Year { get; set; }

    [BindProperty(SupportsGet = true)] public int Month { get; set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(User, cancellationToken);

    public async Task LoadAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        try
        {
            Caller = await _authorisation.ResolveCallerAsync(principal, cancellationToken).ConfigureAwait(false);
        }
        catch (UnauthenticatedCallerException)
        {
            // SS-01: the refusal contract's session-expired state — nothing is read, nothing is rendered.
            SessionExpired = true;
            return;
        }

        Status = await _clocking.TodayStatusAsync(Caller.SamAccountName, cancellationToken).ConfigureAwait(false);

        ButtonLabel = Status switch
        {
            { ClockInAtUtc: null } => "Clock In",
            { ClockOutAtUtc: null } => "Clock Out",
            _ => null
        };

        ButtonKind = Status switch
        {
            { ClockInAtUtc: null } => ClockingKindList.ToStoredValue(ClockingKind.ClockIn),
            { ClockOutAtUtc: null } => ClockingKindList.ToStoredValue(ClockingKind.ClockOut),
            _ => null
        };

        var today = ClockingDay.ResolveCalendarDate(_time.GetUtcNow());
        var month = await _clocking
            .CurrentMonthHistoryAsync(Caller.SamAccountName, today.Year, today.Month, cancellationToken)
            .ConfigureAwait(false);

        History = month
            .Select(row => new ClockingHistoryRow(
                row.CalendarDate,
                row.Kind == ClockingKind.ClockIn ? "Clock In" : "Clock Out",
                ClockingDay.ToMadrid(row.PressedAtUtc).ToString("HH:mm", CultureInfo.InvariantCulture)))
            .ToList();
    }

    /// <summary>
    /// The Export CSV control of CLS-002 — the same INT-003 operation and the same two inline
    /// refusals as CLS-007 (UC-009). A malformed month reference is refused before any call, an
    /// employee is refused server-side, and a directory that cannot be read produces no file.
    /// </summary>
    public async Task<IActionResult> OnGetExportAsync(CancellationToken cancellationToken)
    {
        try
        {
            Caller = await _authorisation.RequireHrAsync(User, cancellationToken).ConfigureAwait(false);
        }
        catch (UnauthenticatedCallerException)
        {
            SessionExpired = true;
            return Page();
        }
        catch (HrAuthorisationException)
        {
            ExportRefused = true;
            return Page();
        }

        if (!ClockingDay.IsCalendarMonth(Year, Month))
        {
            MonthRefused = true;
            return Page();
        }

        try
        {
            var result = await _export.ExportMonthAsync(Year, Month, cancellationToken).ConfigureAwait(false);
            return File(result.Csv, "text/csv", result.FileName);
        }
        catch (DirectoryReadUnavailableException)
        {
            // UC-009 A7: the refusal is an inline state — no partial file is produced.
            NoConnection = true;
            return Page();
        }
    }
}

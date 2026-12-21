using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Infrastructure.AdDirectory;

namespace Portal.Web.Pages.HrClocking;

/// <summary>
/// CLS-007 ClockingReportPage — the HR clocking report screen. The Export CSV control calls
/// INT-003 (UC-009); the guard is the HR AD group rendered and INT-007 RequireHrAsync refused
/// server-side (NFR-005, SS-02). A directory that cannot be read refuses inline with no
/// partial file (UC-009 A7). A malformed month reference is refused inline as well — never
/// defaulted, never thrown (CR #27, TC-056, UC-009 A8). The session-expired refusal (SS-01)
/// is its own inline state, distinct from the HR-only refusal. The month overview of INT-002
/// is the UC-010 increment.
/// </summary>
public class ReportModel : PageModel
{
    private readonly IClockingExport _export;
    private readonly IAuthorisation _authorisation;

    public ReportModel(IClockingExport export, IAuthorisation authorisation)
    {
        _export = export ?? throw new ArgumentNullException(nameof(export));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
    }

    public Caller? Caller { get; private set; }

    /// <summary>SS-02: the authenticated caller is not in the HR AD group.</summary>
    public bool Refused { get; private set; }

    /// <summary>SS-01: the session carries no authenticated AD account — re-authenticate.</summary>
    public bool SessionExpired { get; private set; }

    public bool NoConnection { get; private set; }

    /// <summary>The month reference is outside the calendar: nothing is read and no file is produced.</summary>
    public bool MonthRefused { get; private set; }

    [BindProperty(SupportsGet = true)] public int Year { get; set; }

    [BindProperty(SupportsGet = true)] public int Month { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            Caller = await _authorisation.RequireHrAsync(User, cancellationToken).ConfigureAwait(false);
        }
        catch (UnauthenticatedCallerException)
        {
            SessionExpired = true;
        }
        catch (HrAuthorisationException)
        {
            Refused = true;
        }

        if (!Refused && !SessionExpired && !ClockingDay.IsCalendarMonth(Year, Month))
        {
            MonthRefused = true;
        }

        return Page();
    }

    /// <summary>The Export CSV control — INT-003 ExportMonthAsync returns the CSV (UC-009).</summary>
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
            Refused = true;
            return Page();
        }

        // UC-009 A8, TC-056: a malformed month reference is refused inline before any exporter
        // call — nothing is read and no file is produced for a month nobody asked for.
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
            // UC-009 A7: the export refusal is an inline state — no partial file is produced.
            NoConnection = true;
            return Page();
        }
    }
}

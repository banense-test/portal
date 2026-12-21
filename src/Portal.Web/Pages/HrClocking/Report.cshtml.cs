using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Infrastructure.AdDirectory;

namespace Portal.Web.Pages.HrClocking;

/// <summary>
/// CLS-007 ClockingReportPage — the HR clocking report screen. The Export CSV control calls
/// INT-003 (UC-009); the guard is the HR AD group rendered and INT-007 RequireHrAsync refused
/// server-side (NFR-005, SS-02). A directory that cannot be read refuses inline with no
/// partial file (UC-009 A7). A malformed month reference is refused inline as well — never
/// defaulted, never thrown (CR #27, TC-056, UC-009 A8). The month overview of INT-002 is the
/// UC-010 increment.
/// </summary>
public class ReportModel : PageModel
{
    private readonly IClockingExport _export;
    private readonly IAuthorisation _authorisation;
    private readonly TimeProvider _time;

    public ReportModel(IClockingExport export, IAuthorisation authorisation, TimeProvider? timeProvider = null)
    {
        _export = export ?? throw new ArgumentNullException(nameof(export));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
        _time = timeProvider ?? TimeProvider.System;
    }

    public Caller? Caller { get; private set; }

    public bool Refused { get; private set; }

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
            Refused = true;
        }
        catch (HrAuthorisationException)
        {
            Refused = true;
        }

        if (!Refused && !IsMonthInRange())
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
            Refused = true;
            return Page();
        }
        catch (HrAuthorisationException)
        {
            Refused = true;
            return Page();
        }

        // UC-009 A8, TC-056: a malformed month reference is refused inline before any exporter
        // call — nothing is read and no file is produced for a month nobody asked for.
        if (!IsMonthInRange())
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

    /// <summary>
    /// A malformed month reference (year absent or outside 1..9999, month outside 1..12) is
    /// refused inline: neither INT-002 nor INT-003 is called, nothing is read, no file is
    /// produced (CR #27, TC-056, Design Model UC-009 A8).
    /// </summary>
    private bool IsMonthInRange()
        => Year is >= 1 and <= 9999 && Month is >= 1 and <= 12;
}

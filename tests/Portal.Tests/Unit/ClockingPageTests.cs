using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Category;
using Portal.Api.Clocking;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Tests.StandIns;
using Portal.Web.Pages;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// CLS-002 ClockingView — the clocking page model renders the one button matching the
/// employee's status (FR-001, CON-001) and the employee's own current-month history, the
/// Export CSV control of UC-009 with its two inline refusals, and the SS-01 session-expired
/// state; the page markup carries exactly one page-level script and one clocking button.
/// </summary>
public class ClockingPageTests
{
    private static readonly DateTimeOffset Now = new(2026, 6, 22, 12, 0, 0, TimeSpan.Zero);

    private static ClaimsPrincipal Employee(string account, bool hr = false)
    {
        var claims = new List<Claim> { new("sAMAccountName", account), new("name", account) };
        if (hr)
        {
            claims.Add(new Claim("groups", "Portal-HR"));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "oidc"));
    }

    private static ClockingModel CreateModel(StandInClockingRepository store, IClockingExport? export = null)
    {
        var clocking = new ClockingService(store, new FixedTimeProvider(Now));
        var authorisation = new PortalAuthorizer(new PortalIdentityOptions
        {
            AccountClaimType = "sAMAccountName",
            HrGroupClaimValue = "Portal-HR"
        });
        return new ClockingModel(clocking, authorisation, export ?? new SpyClockingExport(), new FixedTimeProvider(Now));
    }

    private static ClockingModel WithCaller(ClockingModel page, ClaimsPrincipal principal)
    {
        page.PageContext = new PageContext { HttpContext = new DefaultHttpContext { User = principal } };
        return page;
    }

    [Fact]
    public async Task A_day_with_no_clocking_renders_the_Clock_In_button()
    {
        var page = CreateModel(new StandInClockingRepository());

        await page.LoadAsync(Employee("lgomez"));

        Assert.Equal("Clock In", page.ButtonLabel);
        Assert.Equal("ClockIn", page.ButtonKind);
        Assert.False(page.Status.IsComplete);
    }

    [Fact]
    public async Task An_open_day_renders_the_Clock_Out_button()
    {
        var store = new StandInClockingRepository();
        await new ClockingService(store, new FixedTimeProvider(Now))
            .RecordPressAsync("lgomez", ClockingKind.ClockIn, Now.AddHours(-4), Guid.NewGuid());
        var page = CreateModel(store);

        await page.LoadAsync(Employee("lgomez"));

        Assert.Equal("Clock Out", page.ButtonLabel);
        Assert.Equal("ClockOut", page.ButtonKind);
    }

    [Fact]
    public async Task A_completed_day_renders_no_button_at_all()
    {
        var store = new StandInClockingRepository();
        var service = new ClockingService(store, new FixedTimeProvider(Now));
        await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, Now.AddHours(-8), Guid.NewGuid());
        await service.RecordPressAsync("lgomez", ClockingKind.ClockOut, Now.AddHours(-1), Guid.NewGuid());
        var page = CreateModel(store);

        await page.LoadAsync(Employee("lgomez"));

        Assert.Null(page.ButtonLabel);
        Assert.Null(page.ButtonKind);
        Assert.True(page.Status.IsComplete);
    }

    [Fact]
    public async Task The_history_shows_the_callers_own_clockings_with_Madrid_times()
    {
        var store = new StandInClockingRepository();
        // 06:02 UTC on 22 June is 08:02 in Europe/Madrid — the declared example (FR-009).
        await new ClockingService(store, new FixedTimeProvider(Now))
            .RecordPressAsync("lgomez", ClockingKind.ClockIn, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), Guid.NewGuid());
        await new ClockingService(store, new FixedTimeProvider(Now))
            .RecordPressAsync("mtorres", ClockingKind.ClockIn, new DateTimeOffset(2026, 6, 22, 6, 5, 0, TimeSpan.Zero), Guid.NewGuid());
        var page = CreateModel(store);

        await page.LoadAsync(Employee("lgomez"));

        var row = Assert.Single(page.History);
        Assert.Equal(new DateOnly(2026, 6, 22), row.CalendarDate);
        Assert.Equal("Clock In", row.Kind);
        Assert.Equal("08:02", row.TimeLocal);
    }

    [Fact]
    public async Task The_page_resolves_the_caller_through_the_authorisation_interface()
    {
        var page = CreateModel(new StandInClockingRepository());

        await page.LoadAsync(Employee("lgomez"));

        Assert.NotNull(page.Caller);
        Assert.Equal("lgomez", page.Caller!.SamAccountName);
        Assert.Equal(new DateOnly(2026, 6, 22), page.Status.CalendarDate);
    }

    // --- SS-01: the session-expired inline state (refusal contract; Implementation Model#F10) ---

    [Fact]
    public async Task A_page_load_from_a_session_with_no_account_claim_renders_the_session_expired_state_and_reads_nothing()
    {
        var store = new StandInClockingRepository();
        var page = CreateModel(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("name", "Nobody") }, "oidc"));

        await page.LoadAsync(principal);

        Assert.True(page.SessionExpired);
        Assert.Null(page.Caller);
        Assert.Null(page.ButtonLabel);
        Assert.Empty(page.History);
        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task The_export_action_renders_the_session_expired_state_and_calls_no_exporter()
    {
        var export = new SpyClockingExport();
        var page = WithCaller(
            CreateModel(new StandInClockingRepository(), export),
            new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("name", "Nobody") }, "oidc")));
        page.Year = 2026;
        page.Month = 6;

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.SessionExpired);
        Assert.False(page.ExportRefused);
        Assert.Equal(0, export.Calls);
    }

    // --- CLS-002 export entry: INT-003 and its two inline refusals (UC-009) ---

    [Fact]
    public async Task The_export_action_returns_the_CSV_for_the_HR_administrator()
    {
        var export = new SpyClockingExport();
        var page = WithCaller(CreateModel(new StandInClockingRepository(), export), Employee("lgomez", hr: true));
        page.Year = 2026;
        page.Month = 6;

        var result = await page.OnGetExportAsync(CancellationToken.None);

        var file = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("text/csv", file.ContentType);
        Assert.Equal("clocking-2026-06.csv", file.FileDownloadName);
        Assert.Equal(1, export.Calls);
    }

    [Fact]
    public async Task The_export_action_refuses_an_employee_inline_and_calls_no_exporter()
    {
        var export = new SpyClockingExport();
        var page = WithCaller(CreateModel(new StandInClockingRepository(), export), Employee("mtorres"));
        page.Year = 2026;
        page.Month = 6;

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.ExportRefused);
        Assert.Equal(0, export.Calls);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public async Task The_export_action_refuses_a_malformed_month_inline_and_calls_no_exporter(int year, int month)
    {
        var export = new SpyClockingExport();
        var page = WithCaller(CreateModel(new StandInClockingRepository(), export), Employee("lgomez", hr: true));
        page.Year = year;
        page.Month = month;

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.MonthRefused);
        Assert.Equal(0, export.Calls);
    }

    [Fact]
    public async Task The_export_action_stays_inline_with_no_file_when_the_directory_is_unreachable()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        directory.Failure = new DirectoryReadUnavailableException("The Active Directory read failed.");
        var store = new StandInClockingRepository();
        // A clocking row makes the export resolve a name: the directory is read and its failure surfaces.
        await new ClockingService(store, new FixedTimeProvider(Now))
            .RecordPressAsync("lgomez", ClockingKind.ClockIn, new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), Guid.NewGuid());
        var exporter = new ClockingReportExporter(
            store,
            new WorkerCategoryService(new StandInCategoryRepository()),
            directory);
        var page = WithCaller(CreateModel(store, exporter), Employee("lgomez", hr: true));
        page.Year = 2026;
        page.Month = 6;

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.NoConnection);
    }

    [Fact]
    public async Task The_HR_controls_are_rendered_for_the_HR_administrator_only()
    {
        var employee = CreateModel(new StandInClockingRepository());
        var hr = CreateModel(new StandInClockingRepository());

        await employee.LoadAsync(Employee("mtorres"));
        await hr.LoadAsync(Employee("lgomez", hr: true));

        Assert.False(employee.IsHrAdministrator);
        Assert.True(hr.IsHrAdministrator);
    }

    // --- The markup ---

    [Fact]
    public void The_page_markup_references_one_script_and_one_clocking_button()
    {
        var markup = ReadRepoFile(Path.Combine("src", "Portal.Web", "Pages", "Clocking.cshtml"));

        Assert.Contains("<script src=\"~/js/clocking-retry.js\" defer></script>", markup);
        Assert.Equal(1, CountOccurrences(markup, "<script"));
        Assert.Contains("id=\"clocking-button\"", markup);
        Assert.Contains("data-clocking-kind=\"@Model.ButtonKind\"", markup);
        Assert.Contains("handler=Export", markup);
        Assert.Contains("Model.SessionExpired", markup);
    }

    [Fact]
    public void The_script_is_a_page_level_script_with_no_client_framework()
    {
        var script = ReadRepoFile(Path.Combine("src", "Portal.Web", "wwwroot", "js", "clocking-retry.js"));

        foreach (var forbidden in new[] { "import ", "require(", "react", "angular", "vue", "history.pushState" })
        {
            Assert.DoesNotContain(forbidden, script, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void The_script_stamps_the_press_time_generates_a_key_holds_it_locally_and_retries_five_minutes()
    {
        var script = ReadRepoFile(Path.Combine("src", "Portal.Web", "wwwroot", "js", "clocking-retry.js"));

        Assert.Contains("new Date().toISOString()", script);            // the press time, not the receipt time
        Assert.Contains("randomUUID", script);                            // a UUID v4 key at press time
        Assert.Contains("localStorage", script);                          // the press is held in the browser
        Assert.Contains("5 * 60 * 1000", script);                         // the 5-minute retry window (AC-005)
        Assert.Contains("idempotencyKey", script);                        // the same key on every retry
        Assert.Contains("Report it to HR", script);                       // beyond 5 minutes: report to HR
    }

    private static string ReadRepoFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Portal.sln")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var path = Path.Combine(directory!.FullName, relativePath);
        Assert.True(File.Exists(path), $"Expected the source file at {path}.");
        return File.ReadAllText(path);
    }

    private static int CountOccurrences(string text, string token)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(token, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += token.Length;
        }

        return count;
    }

    private sealed class SpyClockingExport : IClockingExport
    {
        public int Calls { get; private set; }

        public Task<ExportResult> ExportMonthAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(new ExportResult
            {
                FileName = $"clocking-{year:D4}-{month:D2}.csv",
                RowCount = 0,
                Csv = new MemoryStream()
            });
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}

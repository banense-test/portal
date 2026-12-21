using System.Security.Claims;
using System.Text;
using Portal.Api.Category;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Infrastructure.Persistence;
using Portal.Tests.StandIns;
using Portal.Web.Pages.HrClocking;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// Black-box and white-box coverage of COMP-004 Clocking Report Export (INT-003, CLS-015,
/// CLS-016) and the export action of CLS-007: the FR-009 eight-column contract, the
/// Europe/Madrid month window, HH:mm without seconds, two-decimal hours from the recorded
/// times, empty (never zero) on an incomplete day, Corrected Y/N, one row per employee per
/// day with at least one clocking (TC-020..TC-032), and the inline refusal of a malformed
/// month reference (TC-056, CR #27).
/// </summary>
public class ClockingReportExporterTests
{
    private static readonly string Header = "EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected";

    // 2026-06-22 is the declared example date; 08:02 Europe/Madrid is 06:02 UTC (UTC+2).
    private static DateTimeOffset Madrid(int hour, int minute, int second = 0)
        => new(2026, 6, 22, hour - 2, minute, second, TimeSpan.Zero);

    private static ClockingRecord Clock(
        string account, DateOnly date, ClockingKind kind, DateTimeOffset pressedUtc,
        bool correction = false, long? supersedes = null, long id = 0, Guid? key = null)
        => new()
        {
            Id = id,
            EmployeeAccount = account,
            CalendarDate = date,
            Kind = kind,
            PressedAtUtc = pressedUtc,
            IdempotencyKey = correction ? null : key ?? Guid.NewGuid(),
            IsCorrection = correction,
            SupersedesClockingId = supersedes
        };

    private static ClockingReportExporter Create(
        IEnumerable<ClockingRecord> rows,
        StandInDirectory? directory = null,
        IDictionary<string, WorkerCategory>? links = null)
        => new(
            new FixtureClockingRepository(rows),
            new WorkerCategoryService(new StandInCategoryRepository(links)),
            directory ?? StandInDirectory.WithDeclaredFixture());

    private static async Task<string[]> LinesAsync(ExportResult result)
    {
        using var reader = new StreamReader(result.Csv, Encoding.UTF8);
        var text = await reader.ReadToEndAsync();
        return text.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
    }

    // --- Black-box: the FR-009 contract ---

    [Fact]
    public async Task The_header_is_the_eight_declared_columns_in_order()
    {
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal(Header, lines[0]);
    }

    [Fact]
    public async Task A_complete_day_exports_the_exact_declared_line()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(
            new[]
            {
                Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1),
                Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3), id: 2)
            },
            links: new Dictionary<string, WorkerCategory> { ["lgomez"] = WorkerCategory.FullTime });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal("lgomez,Laura Gomez,Full-time,2026-06-22,08:02,17:03,9.02,N", lines[1]);
    }

    [Fact]
    public async Task One_row_per_employee_per_day_with_at_least_one_clocking_and_none_for_a_day_without_one()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[]
        {
            Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3), id: 2),
            Clock("jperez", date, ClockingKind.ClockIn, Madrid(9, 0), id: 3)
        });

        var result = await export.ExportMonthAsync(2026, 6);
        var lines = await LinesAsync(result);

        Assert.Equal(2, result.RowCount);
        Assert.Equal(3, lines.Length);
        Assert.Equal(1, lines.Count(line => line.StartsWith("lgomez,", StringComparison.Ordinal)));
        Assert.Equal(1, lines.Count(line => line.StartsWith("jperez,", StringComparison.Ordinal)));
        Assert.DoesNotContain(lines, line => line.Contains("mtorres,", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ClockIn_and_ClockOut_are_Madrid_local_HH_mm_without_seconds()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[]
        {
            Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2, 45), id: 1),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3, 30), id: 2)
        });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));
        var fields = lines[1].Split(',');

        Assert.Equal("08:02", fields[4]);
        Assert.Equal("17:03", fields[5]);
    }

    [Fact]
    public async Task HoursWorked_is_two_decimals_from_the_recorded_times_not_the_minute_rounded_values()
    {
        // 08:02:00 to 17:03:30 = 9.025 h -> 9.03. From the shown minutes (08:02 to 17:03) it would be 9.02.
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[]
        {
            Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3, 30), id: 2)
        });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));
        var fields = lines[1].Split(',');

        Assert.Equal("9.03", fields[6]);
    }

    [Fact]
    public async Task A_missing_clock_out_exports_empty_ClockOut_and_HoursWorked_and_the_row_is_still_exported()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[] { Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1) });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));
        var fields = lines[1].Split(',');

        Assert.Equal(2, lines.Length);
        Assert.Equal("08:02", fields[4]);
        Assert.Equal(string.Empty, fields[5]);
        Assert.Equal(string.Empty, fields[6]);
        Assert.Equal("N", fields[7]);
    }

    [Fact]
    public async Task Corrected_is_Y_when_HR_corrected_or_inserted_a_clocking_of_the_day_and_N_otherwise()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[]
        {
            Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(19, 0), correction: true, supersedes: 2, id: 3),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3), id: 2),
            Clock("jperez", date, ClockingKind.ClockIn, Madrid(9, 0), id: 4)
        });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal("Y", lines.Single(l => l.StartsWith("lgomez,", StringComparison.Ordinal)).Split(',')[7]);
        Assert.Equal("N", lines.Single(l => l.StartsWith("jperez,", StringComparison.Ordinal)).Split(',')[7]);
    }

    [Fact]
    public async Task WorkerCategory_is_empty_when_no_link_exists_and_the_declared_text_when_it_does()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(
            new[]
            {
                Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 1),
                Clock("jperez", date, ClockingKind.ClockIn, Madrid(9, 0), id: 2)
            },
            links: new Dictionary<string, WorkerCategory> { ["lgomez"] = WorkerCategory.PartTime });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal("Part-time", lines.Single(l => l.StartsWith("lgomez,", StringComparison.Ordinal)).Split(',')[2]);
        Assert.Equal(string.Empty, lines.Single(l => l.StartsWith("jperez,", StringComparison.Ordinal)).Split(',')[2]);
    }

    [Fact]
    public async Task Date_is_written_ISO_8601()
    {
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 5), ClockingKind.ClockIn, Madrid(8, 2), id: 1) });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal("2026-06-05", lines[1].Split(',')[3]);
    }

    [Fact]
    public async Task When_the_directory_is_unreachable_the_export_fails_and_produces_no_file()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        directory.Failure = new DirectoryReadUnavailableException("The Active Directory read failed.");
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) }, directory);

        await Assert.ThrowsAsync<DirectoryReadUnavailableException>(() => export.ExportMonthAsync(2026, 6));
    }

    // --- White-box: the decision branches of the export ---

    [Fact]
    public async Task The_effective_row_of_a_supersession_chain_is_exported_and_the_original_is_not()
    {
        var date = new DateOnly(2026, 6, 22);
        var export = Create(new[]
        {
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(17, 3), id: 10),
            Clock("lgomez", date, ClockingKind.ClockIn, Madrid(8, 2), id: 11),
            Clock("lgomez", date, ClockingKind.ClockOut, Madrid(18, 0), correction: true, supersedes: 10, id: 12)
        });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));
        var fields = lines[1].Split(',');

        Assert.Equal("18:00", fields[5]);
        Assert.Equal("Y", fields[7]);
    }

    [Fact]
    public async Task The_month_window_includes_the_first_and_the_last_day_and_excludes_another_month()
    {
        var export = Create(new[]
        {
            Clock("lgomez", new DateOnly(2026, 5, 31), ClockingKind.ClockIn, new DateTimeOffset(2026, 5, 31, 6, 2, 0, TimeSpan.Zero), id: 1),
            Clock("lgomez", new DateOnly(2026, 6, 1), ClockingKind.ClockIn, new DateTimeOffset(2026, 6, 1, 6, 2, 0, TimeSpan.Zero), id: 2),
            Clock("lgomez", new DateOnly(2026, 6, 30), ClockingKind.ClockIn, new DateTimeOffset(2026, 6, 30, 6, 2, 0, TimeSpan.Zero), id: 3),
            Clock("lgomez", new DateOnly(2026, 7, 1), ClockingKind.ClockIn, new DateTimeOffset(2026, 7, 1, 6, 2, 0, TimeSpan.Zero), id: 4)
        });

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal(3, lines.Length);
        Assert.Equal("2026-06-01", lines[1].Split(',')[3]);
        Assert.Equal("2026-06-30", lines[2].Split(',')[3]);
    }

    [Fact]
    public async Task An_empty_month_returns_the_header_only_and_reads_no_directory()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        var export = Create(Array.Empty<ClockingRecord>(), directory);

        var result = await export.ExportMonthAsync(2026, 6);
        var lines = await LinesAsync(result);

        Assert.Equal(0, result.RowCount);
        Assert.Equal(Header, Assert.Single(lines));
        Assert.Equal(0, directory.ReadCount);
    }

    [Fact]
    public async Task A_month_outside_1_to_12_is_refused()
    {
        var export = Create(Array.Empty<ClockingRecord>());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => export.ExportMonthAsync(2026, 0));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => export.ExportMonthAsync(2026, 13));
    }

    [Fact]
    public async Task A_full_name_carrying_a_comma_is_quoted()
    {
        var directory = new StandInDirectory(new[]
        {
            new AdUserRecord { AdUserId = "lgomez", DisplayName = "Gomez, Laura" }
        });
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) }, directory);

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.StartsWith("lgomez,\"Gomez, Laura\",", lines[1]);
    }

    [Fact]
    public async Task The_export_reads_the_directory_for_the_accounts_and_uses_the_AD_name()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        var export = Create(new[] { Clock("mtorres", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) }, directory);

        var lines = await LinesAsync(await export.ExportMonthAsync(2026, 6));

        Assert.Equal("Miguel Torres", lines[1].Split(',')[1]);
        Assert.NotNull(directory.LastQuery);
        Assert.Contains("mtorres", directory.LastQuery!.Accounts!);
    }

    // --- The CLS-007 export action and its malformed-month refusal (CR #27, TC-056, UC-009 A8) ---

    private static ClaimsPrincipal Caller(bool hr)
    {
        var claims = new List<Claim>
        {
            new("sAMAccountName", "lgomez"),
            new("name", "Laura Gomez")
        };
        if (hr)
        {
            claims.Add(new Claim("groups", "Portal-HR"));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "oidc"));
    }

    private static ReportModel Report(ClockingReportExporter export, bool hr, int year, int month)
    {
        var page = new ReportModel(export, new PortalAuthorizer(new PortalIdentityOptions { HrGroupClaimValue = "Portal-HR" }), new FixedTimeProvider())
        {
            Year = year,
            Month = month
        };
        page.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
        {
            HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = Caller(hr) }
        };
        return page;
    }

    private static ReportModel Report(SpyClockingExport export, bool hr, int year, int month)
    {
        var page = new ReportModel(export, new PortalAuthorizer(new PortalIdentityOptions { HrGroupClaimValue = "Portal-HR" }), new FixedTimeProvider())
        {
            Year = year,
            Month = month
        };
        page.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
        {
            HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext { User = Caller(hr) }
        };
        return page;
    }

    [Fact]
    public async Task The_export_action_returns_the_CSV_for_the_HR_administrator_for_the_requested_month()
    {
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) });
        var page = Report(export, hr: true, year: 2026, month: 6);

        var result = await page.OnGetExportAsync(CancellationToken.None);

        var file = Assert.IsType<Microsoft.AspNetCore.Mvc.FileStreamResult>(result);
        Assert.Equal("text/csv", file.ContentType);
        Assert.Equal("clocking-2026-06.csv", file.FileDownloadName);
    }

    [Fact]
    public async Task The_export_action_is_refused_for_an_employee_and_writes_no_file()
    {
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) });
        var page = Report(export, hr: false, year: 2026, month: 6);

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
        Assert.True(page.Refused);
    }

    [Fact]
    public async Task The_export_action_stays_inline_with_no_file_when_the_directory_is_unreachable()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        directory.Failure = new DirectoryReadUnavailableException("The Active Directory read failed.");
        var export = Create(new[] { Clock("lgomez", new DateOnly(2026, 6, 22), ClockingKind.ClockIn, Madrid(8, 2), id: 1) }, directory);
        var page = Report(export, hr: true, year: 2026, month: 6);

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
        Assert.True(page.NoConnection);
    }

    // --- TC-056 / CR #27: every malformed month reference is refused inline, never defaulted ---

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 3)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    [InlineData(-1, 6)]
    [InlineData(10000, 6)]
    public async Task A_report_request_with_a_malformed_month_reference_refuses_inline_and_reads_nothing(int year, int month)
    {
        var spy = new SpyClockingExport();
        var page = Report(spy, hr: true, year: year, month: month);

        var result = await page.OnGetAsync(CancellationToken.None);

        Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
        Assert.True(page.MonthRefused);
        Assert.False(page.Refused);
        Assert.Equal(year, page.Year);
        Assert.Equal(month, page.Month);
        Assert.Equal(0, spy.Calls);
    }

    [Fact]
    public async Task A_report_request_with_a_valid_year_and_month_keeps_them_untouched()
    {
        var export = Create(Array.Empty<ClockingRecord>());
        var page = Report(export, hr: true, year: 2025, month: 12);

        await page.OnGetAsync(CancellationToken.None);

        Assert.Equal(2025, page.Year);
        Assert.Equal(12, page.Month);
        Assert.False(page.MonthRefused);
        Assert.False(page.Refused);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 3)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public async Task The_export_action_refuses_a_malformed_month_reference_inline_and_never_calls_the_exporter(int year, int month)
    {
        var spy = new SpyClockingExport();
        var page = Report(spy, hr: true, year: year, month: month);

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<Microsoft.AspNetCore.Mvc.RazorPages.PageResult>(result);
        Assert.True(page.MonthRefused);
        Assert.Equal(0, spy.Calls);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 6, 22, 10, 0, 0, TimeSpan.Zero);
    }

    /// <summary>Records whether INT-003 was reached: a malformed month must never call it (TC-056).</summary>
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

    /// <summary>Stand-in for TBL-001: holds rows and applies the Madrid month window the store applies.</summary>
    private sealed class FixtureClockingRepository : IClockingRepository
    {
        private readonly List<ClockingRecord> _rows;

        public FixtureClockingRepository(IEnumerable<ClockingRecord> rows) => _rows = rows.ToList();

        public Task<ClockingRecord?> FindEffectiveAsync(string account, DateOnly calendarDate, ClockingKind kind, CancellationToken cancellationToken = default)
            => Task.FromResult(_rows.FirstOrDefault(r =>
                r.EmployeeAccount == account && r.CalendarDate == calendarDate && r.Kind == kind));

        public Task<ClockingRecord?> FindByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
            => Task.FromResult(_rows.FirstOrDefault(r => r.IdempotencyKey == idempotencyKey));

        public Task<IReadOnlyList<ClockingRecord>> FindByAccountMonthAsync(string account, int year, int month, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ClockingRecord>>(
                MonthRows(year, month).Where(r => r.EmployeeAccount == account).ToList());

        public Task<IReadOnlyList<ClockingRecord>> FindByMadridMonthAsync(int year, int month, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ClockingRecord>>(MonthRows(year, month).ToList());

        public Task<long> InsertAsync(ClockingRecord record, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("The export never writes (FR-009).");

        private IEnumerable<ClockingRecord> MonthRows(int year, int month)
        {
            var (first, last) = ClockingDay.MonthWindow(year, month);
            return _rows
                .Where(r => r.CalendarDate >= first && r.CalendarDate <= last)
                .OrderBy(r => r.CalendarDate)
                .ThenBy(r => r.EmployeeAccount, StringComparer.Ordinal)
                .ThenBy(r => r.Id);
        }
    }
}

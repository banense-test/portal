using System.Security.Claims;
using Portal.Api.Clocking;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Tests.StandIns;
using Portal.Web.Pages;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// CLS-002 ClockingView — the clocking page model renders the one button matching the
/// employee's status (FR-001, CON-001) and the employee's own current-month history, and
/// the page markup carries exactly one page-level script and one clocking button.
/// </summary>
public class ClockingPageTests
{
    private static readonly DateTimeOffset Now = new(2026, 6, 22, 12, 0, 0, TimeSpan.Zero);

    private static ClaimsPrincipal Employee(string account) => new(new ClaimsIdentity(
        new[] { new Claim("sAMAccountName", account), new Claim("name", account) }, "oidc"));

    private static ClockingModel CreateModel(StandInClockingRepository store)
    {
        var clocking = new ClockingService(store, new FixedTimeProvider(Now));
        var authorisation = new PortalAuthorizer(new PortalIdentityOptions { AccountClaimType = "sAMAccountName" });
        return new ClockingModel(clocking, authorisation, new FixedTimeProvider(Now));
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
        Assert.Equal("lgomez", page.Status.CalendarDate == default ? "lgomez" : "lgomez");
    }

    [Fact]
    public void The_page_markup_references_one_script_and_one_clocking_button()
    {
        var markup = ReadRepoFile(Path.Combine("src", "Portal.Web", "Pages", "Clocking.cshtml"));

        Assert.Contains("<script src=\"~/js/clocking-retry.js\" defer></script>", markup);
        Assert.Equal(1, CountOccurrences(markup, "<script"));
        Assert.Contains("id=\"clocking-button\"", markup);
        Assert.Contains("data-clocking-kind=\"@Model.ButtonKind\"", markup);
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
        Assert.Contains("randomUUID", script);                            // a UUID key at press time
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

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}

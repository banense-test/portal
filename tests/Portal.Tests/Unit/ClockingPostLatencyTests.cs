using System.Diagnostics;
using System.Security.Claims;
using Portal.Api.Clocking;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Tests.StandIns;
using Xunit;
using Xunit.Abstractions;

namespace Portal.Tests.Unit;

/// <summary>
/// R006 acceptance criterion (NFR-001): the clocking operation (COMP-002) responds within
/// the 1-second budget, as one insert and no audit write and no external call on its path.
/// The full-page-load threshold of NFR-001 is measured by a human on the corporate network
/// (CONTRIBUTING §3 — Tests); what CI can hold is the server-side engineering target and
/// the shape of the path: record the measured server time in the test output.
/// </summary>
public class ClockingPostLatencyTests
{
    private readonly ITestOutputHelper _output;

    public ClockingPostLatencyTests(ITestOutputHelper output) => _output = output;

    private static readonly DateTimeOffset PressTime = new(2026, 6, 22, 6, 2, 0, TimeSpan.Zero);

    private static ClaimsPrincipal Employee() => new(new ClaimsIdentity(
        new[] { new Claim("sAMAccountName", "lgomez"), new Claim("name", "lgomez") }, "oidc"));

    [Fact]
    public async Task Clocking_press_answers_within_the_NFR001_one_second_budget()
    {
        var store = new StandInClockingRepository();
        var clocking = new ClockingService(store, new FixedTimeProvider(PressTime));
        var handler = new ClockingPressHandler(clocking, new PortalAuthorizer(
            new PortalIdentityOptions { AccountClaimType = "sAMAccountName" }));

        // Warm the path so the measurement is of the operation, not of first-call JIT.
        for (var i = 0; i < 20; i++)
        {
            await handler.HandleAsync(Employee(), new ClockingPressRequest(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));
            store = new StandInClockingRepository();
            clocking = new ClockingService(store, new FixedTimeProvider(PressTime));
            handler = new ClockingPressHandler(clocking, new PortalAuthorizer(
                new PortalIdentityOptions { AccountClaimType = "sAMAccountName" }));
        }

        var stopwatch = Stopwatch.StartNew();
        var outcome = await handler.HandleAsync(
            Employee(), new ClockingPressRequest(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));
        stopwatch.Stop();

        _output.WriteLine($"Clocking POST (server side, stand-in store): {stopwatch.Elapsed.TotalMilliseconds:F3} ms — NFR-001 budget 1000 ms.");

        Assert.True(outcome.Accepted);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(1),
            $"NFR-001: the clocking operation took {stopwatch.Elapsed.TotalMilliseconds:F0} ms — over the 1 s budget.");
        Assert.Equal(1, store.RowCount); // one insert, nothing else
    }

    [Fact]
    public async Task The_press_path_touches_only_the_clocking_family_and_writes_no_audit_row()
    {
        var store = new StandInClockingRepository();
        var clocking = new ClockingService(store, new FixedTimeProvider(PressTime));
        var handler = new ClockingPressHandler(clocking, new PortalAuthorizer(
            new PortalIdentityOptions { AccountClaimType = "sAMAccountName" }));

        await handler.HandleAsync(
            Employee(), new ClockingPressRequest(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));

        var row = Assert.Single(store.Rows);
        Assert.False(row.IsCorrection);
        Assert.Null(row.SupersedesClockingId);
        Assert.NotNull(row.IdempotencyKey);
        Assert.Equal(PressTime, row.PressedAtUtc);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}

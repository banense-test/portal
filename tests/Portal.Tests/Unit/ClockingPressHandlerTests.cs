using System.Security.Claims;
using Portal.Api.Clocking;
using Portal.Api.Identity;
using Portal.Domain.Clocking;
using Portal.Tests.StandIns;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// The clocking POST of COMP-002: CLS-012 ClockingService through INT-001 behind the
/// handler that resolves the caller through INT-007. Black-box on the contract, white-box
/// on every refusal branch.
/// </summary>
public class ClockingPressHandlerTests
{
    private static readonly DateTimeOffset PressTime = new(2026, 6, 22, 6, 2, 0, TimeSpan.Zero);

    private static ClaimsPrincipal Employee(string account, bool hr = false)
    {
        var claims = new List<Claim> { new("sAMAccountName", account), new("name", account) };
        if (hr)
        {
            claims.Add(new Claim("groups", "cn=portal-hr"));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "oidc"));
    }

    private static ClockingPressHandler CreateHandler(StandInClockingRepository store)
    {
        var clocking = new ClockingService(store, new FixedTimeProvider(PressTime));
        var authorisation = new PortalAuthorizer(new PortalIdentityOptions
        {
            HrGroupClaimValue = "cn=portal-hr",
            AccountClaimType = "sAMAccountName"
        });

        return new ClockingPressHandler(clocking, authorisation);
    }

    [Fact]
    public async Task A_press_is_recorded_against_the_account_in_the_session()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var key = Guid.NewGuid();

        var outcome = await handler.HandleAsync(
            Employee("lgomez"), new ClockingPressRequest(ClockingKind.ClockIn, PressTime, key));

        Assert.True(outcome.Accepted);
        Assert.False(outcome.Recorded!.WasDuplicate);
        Assert.Equal(PressTime, outcome.Recorded.PressedAtUtc);
        Assert.Equal("lgomez", Assert.Single(store.Rows).EmployeeAccount);
    }

    [Fact]
    public async Task A_repeated_key_answers_the_stored_row_and_writes_nothing()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var key = Guid.NewGuid();
        var request = new ClockingPressRequest(ClockingKind.ClockIn, PressTime, key);

        var first = await handler.HandleAsync(Employee("lgomez"), request);
        var second = await handler.HandleAsync(Employee("lgomez"), request);

        Assert.Equal(1, store.RowCount);
        Assert.Equal(first.Recorded!.Id, second.Recorded!.Id);
        Assert.True(second.Recorded.WasDuplicate);
    }

    [Fact]
    public async Task A_press_with_no_authenticated_session_is_refused()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        await Assert.ThrowsAsync<UnauthenticatedCallerException>(() => handler.HandleAsync(
            anonymous, new ClockingPressRequest(ClockingKind.ClockIn, PressTime, Guid.NewGuid())));

        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public void TryParseRequest_reads_kind_pressed_time_and_key()
    {
        var key = Guid.NewGuid();
        var json = "{\"kind\":\"ClockIn\",\"pressedAtUtc\":\"2026-06-22T06:02:00Z\",\"idempotencyKey\":\"" + key + "\"}";

        var parsed = ClockingPressHandler.TryParseRequest(json, out var request, out var error);

        Assert.True(parsed);
        Assert.Null(error);
        Assert.Equal(ClockingKind.ClockIn, request!.Kind);
        Assert.Equal(PressTime, request.PressedAtUtc);
        Assert.Equal(key, request.IdempotencyKey);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"kind\":\"Lunch\",\"pressedAtUtc\":\"2026-06-22T06:02:00Z\",\"idempotencyKey\":\"6f9619ff-8b86-d011-b42d-00c04fc964ff\"}")]
    [InlineData("{\"kind\":\"ClockIn\",\"pressedAtUtc\":\"yesterday\",\"idempotencyKey\":\"6f9619ff-8b86-d011-b42d-00c04fc964ff\"}")]
    [InlineData("{\"kind\":\"ClockIn\",\"pressedAtUtc\":\"2026-06-22T06:02:00Z\",\"idempotencyKey\":\"00000000-0000-0000-0000-000000000000\"}")]
    [InlineData("{\"kind\":\"ClockIn\"}")]
    public void TryParseRequest_refuses_a_malformed_or_incomplete_body(string json)
    {
        var parsed = ClockingPressHandler.TryParseRequest(json, out var request, out var error);

        Assert.False(parsed);
        Assert.Null(request);
        Assert.NotNull(error);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}

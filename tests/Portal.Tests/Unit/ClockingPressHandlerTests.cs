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
/// on every refusal branch — including the SS-01 branch Implementation Model#F10 named: an
/// authenticated session carrying no AD account claim is answered 401 and writes no row.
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

    private static string Body(ClockingKind kind, DateTimeOffset pressedAtUtc, Guid key)
        => $"{{\"kind\":\"{ClockingKindList.ToStoredValue(kind)}\",\"pressedAtUtc\":\"{pressedAtUtc:O}\",\"idempotencyKey\":\"{key}\"}}";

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

    // --- API-001 AnswerAsync: every answer the contract table declares, in one place (F10) ---

    [Fact]
    public async Task An_authenticated_session_with_no_account_claim_is_answered_401_and_writes_no_row()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("name", "Nobody") }, "oidc"));

        var answer = await handler.AnswerAsync(principal, Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));

        Assert.Equal(ClockingPressHandler.UnauthenticatedStatus, answer.StatusCode);
        Assert.Equal(ClockingPressHandler.SessionEndedMessage, answer.Error);
        Assert.Contains("Sign in again", answer.Error);
        Assert.Contains("not recorded", answer.Error);
        // SS-01 (F11): the employee-facing copy carries the cause and the act, never the internal mechanism id.
        Assert.DoesNotContain("SS-01", answer.Error);
        Assert.Null(answer.Recorded);
        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task An_unauthenticated_principal_is_answered_401_and_writes_no_row()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        var answer = await handler.AnswerAsync(anonymous, Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));

        Assert.Equal(ClockingPressHandler.UnauthenticatedStatus, answer.StatusCode);
        Assert.Null(answer.Recorded);
        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task A_valid_press_is_answered_200_with_the_recorded_row()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);

        var answer = await handler.AnswerAsync(Employee("lgomez"), Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));

        Assert.Equal(ClockingPressHandler.OkStatus, answer.StatusCode);
        Assert.NotNull(answer.Recorded);
        Assert.False(answer.Recorded!.WasDuplicate);
        Assert.Equal(PressTime, answer.Recorded.PressedAtUtc);
        Assert.Null(answer.Error);
        Assert.Equal(1, store.RowCount);
    }

    [Fact]
    public async Task A_retry_with_the_same_key_is_answered_200_as_a_duplicate_and_writes_nothing()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);
        var body = Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid());

        await handler.AnswerAsync(Employee("lgomez"), body);
        var second = await handler.AnswerAsync(Employee("lgomez"), body);

        Assert.Equal(ClockingPressHandler.OkStatus, second.StatusCode);
        Assert.True(second.Recorded!.WasDuplicate);
        Assert.Equal(1, store.RowCount);
    }

    [Fact]
    public async Task A_malformed_body_is_answered_400_and_writes_nothing()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);

        var answer = await handler.AnswerAsync(Employee("lgomez"), "not json");

        Assert.Equal(ClockingPressHandler.BadRequestStatus, answer.StatusCode);
        Assert.NotNull(answer.Error);
        Assert.Null(answer.Recorded);
        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task A_second_clock_in_on_the_same_day_is_answered_409_and_writes_no_second_row()
    {
        var store = new StandInClockingRepository();
        var handler = CreateHandler(store);

        var first = await handler.AnswerAsync(Employee("lgomez"), Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));
        var second = await handler.AnswerAsync(Employee("lgomez"), Body(ClockingKind.ClockIn, PressTime, Guid.NewGuid()));

        Assert.Equal(ClockingPressHandler.OkStatus, first.StatusCode);
        Assert.Equal(ClockingPressHandler.RuleViolationStatus, second.StatusCode);
        Assert.Contains("CON-001", second.Error);
        Assert.Equal(1, store.RowCount);
    }

    [Fact]
    public void TryParseRequest_reads_kind_pressed_time_and_key()
    {
        var key = Guid.NewGuid();
        var json = $"{{\"kind\":\"ClockIn\",\"pressedAtUtc\":\"2026-06-22T06:02:00Z\",\"idempotencyKey\":\"{key}\"}}";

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

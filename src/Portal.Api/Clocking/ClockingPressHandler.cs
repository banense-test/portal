using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Portal.Api.Identity;
using Portal.Domain.Clocking;

namespace Portal.Api.Clocking;

/// <summary>The body of the clocking POST: the press time and the key the browser generated (AC-005).</summary>
public sealed record ClockingPressRequest(ClockingKind Kind, DateTimeOffset PressedAtUtc, Guid IdempotencyKey);

/// <summary>What the POST answered: the recorded clocking, or the reason it was refused.</summary>
public sealed record ClockingPressOutcome(bool Accepted, RecordedClocking? Recorded, string? Refusal);

/// <summary>
/// The answer API-001 carries: the HTTP status the contract declares (200, 400, 401, 409), the
/// recorded row on 200 and the reason on every refusal.
/// </summary>
public sealed record ClockingPressAnswer(int StatusCode, RecordedClocking? Recorded = null, string? Error = null);

/// <summary>
/// The clocking POST of COMP-002 — resolves the caller through INT-007 and records the press
/// through INT-001. The caller's account is the one the session carries (CON-009), never a
/// value from the request body.
/// </summary>
public sealed class ClockingPressHandler
{
    /// <summary>API-001: the press was recorded, or it is a duplicate carrying the stored row (AC-005).</summary>
    public const int OkStatus = 200;

    /// <summary>API-001: the body is malformed — terminal, the script retries nothing.</summary>
    public const int BadRequestStatus = 400;

    /// <summary>API-001: SS-01 — the session carries no authenticated AD account claim.</summary>
    public const int UnauthenticatedStatus = 401;

    /// <summary>API-001: the day rule of CON-001 refuses the press — terminal, no retry.</summary>
    public const int RuleViolationStatus = 409;

    /// <summary>
    /// The employee-facing reason of the SS-01 answer: the notice names the cause and the act —
    /// re-authenticate; the press was not recorded (Design Model, UI Patterns — failure notice
    /// names its cause). The mechanism id SS-01 stays in this contract comment and in the
    /// white-box assertion, never in the copy the employee reads (NFR-009 — the two on-screen
    /// actors are Employee and HR Administrator).
    /// </summary>
    public const string SessionEndedMessage = "Your session ended. Sign in again — the clocking was not recorded.";

    private readonly IClocking _clocking;
    private readonly IAuthorisation _authorisation;

    public ClockingPressHandler(IClocking clocking, IAuthorisation authorisation)
    {
        _clocking = clocking ?? throw new ArgumentNullException(nameof(clocking));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
    }

    /// <summary>
    /// API-001 answered once: the body is parsed (400), the caller is resolved through INT-007
    /// (SS-01 → 401, the session-expired refusal of the refusal contract) and the press is
    /// recorded through INT-001 (CON-001 → 409; AC-005 → 200). Every typed refusal this entry
    /// can reach is translated here, so none reaches the employee as an unhandled error and the
    /// page script never classifies a session anomaly as a transient failure to retry.
    /// </summary>
    public async Task<ClockingPressAnswer> AnswerAsync(
        ClaimsPrincipal principal, string json, CancellationToken cancellationToken = default)
    {
        if (!TryParseRequest(json, out var request, out var parseError))
        {
            return new ClockingPressAnswer(BadRequestStatus, Error: parseError);
        }

        try
        {
            var outcome = await HandleAsync(principal, request!, cancellationToken).ConfigureAwait(false);
            return new ClockingPressAnswer(OkStatus, Recorded: outcome.Recorded);
        }
        catch (UnauthenticatedCallerException)
        {
            // SS-01: the request carries no authenticated AD account claim. Nothing was written.
            return new ClockingPressAnswer(UnauthenticatedStatus, Error: SessionEndedMessage);
        }
        catch (ClockingRuleViolationException violation)
        {
            // CON-001: a second effective Clock In on that date, or a Clock Out with no Clock In.
            return new ClockingPressAnswer(RuleViolationStatus, Error: violation.Message);
        }
    }

    public async Task<ClockingPressOutcome> HandleAsync(
        ClaimsPrincipal principal, ClockingPressRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var caller = await _authorisation.ResolveCallerAsync(principal, cancellationToken).ConfigureAwait(false);
        var recorded = await _clocking
            .RecordPressAsync(caller.SamAccountName, request.Kind, request.PressedAtUtc, request.IdempotencyKey, cancellationToken)
            .ConfigureAwait(false);

        return new ClockingPressOutcome(true, recorded, null);
    }

    /// <summary>Parse the POST body. Only kind, pressedAtUtc and idempotencyKey are read.</summary>
    public static bool TryParseRequest(string json, out ClockingPressRequest? request, out string? error)
    {
        request = null;
        error = null;

        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            if (!root.TryGetProperty("kind", out var kindElement)
                || !ClockingKindList.TryParse(kindElement.GetString(), out var kind))
            {
                error = "kind must be ClockIn or ClockOut (CON-001).";
                return false;
            }

            if (!root.TryGetProperty("pressedAtUtc", out var pressedElement)
                || !DateTimeOffset.TryParse(
                    pressedElement.GetString(), CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var pressedAtUtc))
            {
                error = "pressedAtUtc must be an ISO 8601 instant (AC-005).";
                return false;
            }

            if (!root.TryGetProperty("idempotencyKey", out var keyElement)
                || !Guid.TryParse(keyElement.GetString(), out var key)
                || key == Guid.Empty)
            {
                error = "idempotencyKey must be a non-empty GUID (AC-005).";
                return false;
            }

            request = new ClockingPressRequest(kind, pressedAtUtc.ToUniversalTime(), key);
            return true;
        }
        catch (JsonException)
        {
            error = "The request body is not valid JSON.";
            return false;
        }
    }
}

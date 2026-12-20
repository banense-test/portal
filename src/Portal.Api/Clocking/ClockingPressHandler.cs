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
/// The clocking POST of COMP-002 — resolves the caller through INT-007 and records the press
/// through INT-001. The caller's account is the one the session carries (CON-009), never a
/// value from the request body.
/// </summary>
public sealed class ClockingPressHandler
{
    private readonly IClocking _clocking;
    private readonly IAuthorisation _authorisation;

    public ClockingPressHandler(IClocking clocking, IAuthorisation authorisation)
    {
        _clocking = clocking ?? throw new ArgumentNullException(nameof(clocking));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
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

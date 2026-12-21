using System.Security.Claims;

namespace Portal.Api.Identity;

/// <summary>
/// INT-007 Authorisation — offered by COMP-008 Identity and Authorisation.
/// Two levels only, resolved from the session's AD group claim (NFR-005).
/// </summary>
public interface IAuthorisation
{
    /// <summary>Resolve the caller's sAMAccountName and AD-group level from the authenticated session.</summary>
    Task<Caller> ResolveCallerAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default);

    /// <summary>Return the caller when the session grants the HR level; otherwise fail (SS-02).</summary>
    Task<Caller> RequireHrAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default);
}

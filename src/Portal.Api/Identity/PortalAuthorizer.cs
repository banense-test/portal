using System.Security.Claims;

namespace Portal.Api.Identity;

/// <summary>
/// CLS-023 PortalAuthorizer — implements INT-007 for COMP-008 Identity and Authorisation.
/// Two levels only, read from the AD group claim of the session (NFR-005). The worker
/// category never participates in this decision. Settings come from configuration
/// placeholders (CON-017).
/// </summary>
public sealed class PortalAuthorizer : IAuthorisation
{
    private readonly PortalIdentityOptions _options;

    public PortalAuthorizer(PortalIdentityOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<Caller> ResolveCallerAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthenticatedCallerException("SS-01: the request carries no authenticated session.");
        }

        var account = principal.FindFirst(_options.AccountClaimType)?.Value;
        if (string.IsNullOrWhiteSpace(account))
        {
            throw new UnauthenticatedCallerException("SS-01: the session carries no AD account claim.");
        }

        var displayName = principal.FindFirst(_options.DisplayNameClaimType)?.Value;

        return Task.FromResult(new Caller
        {
            SamAccountName = account.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? account.Trim() : displayName,
            IsHrAdministrator = IsHrAdministrator(principal)
        });
    }

    public async Task<Caller> RequireHrAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        var caller = await ResolveCallerAsync(principal, cancellationToken).ConfigureAwait(false);

        if (!caller.IsHrAdministrator)
        {
            throw new HrAuthorisationException("SS-02: the caller is not in the HR AD group.");
        }

        return caller;
    }

    private bool IsHrAdministrator(ClaimsPrincipal principal)
    {
        if (string.IsNullOrWhiteSpace(_options.HrGroupClaimValue))
        {
            return false;
        }

        return principal
            .FindAll(_options.GroupClaimType)
            .Any(claim => string.Equals(claim.Value, _options.HrGroupClaimValue, StringComparison.OrdinalIgnoreCase));
    }
}

using System.Security.Claims;
using Portal.Api.Identity;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// CLS-023 PortalAuthorizer (COMP-008, INT-007): two levels from the AD group claim only
/// (NFR-005), settings from configuration placeholders (CON-017).
/// </summary>
public class PortalAuthorizerTests
{
    private static PortalIdentityOptions Options() => new()
    {
        Issuer = "https://stand-in-issuer.example",
        ClientId = "stand-in-client",
        ClientSecret = "stand-in-secret",
        HrGroupClaimValue = "CN=Portal-HR,OU=Groups,DC=cubacorp,DC=example"
    };

    private static ClaimsPrincipal Principal(string account, bool hr, bool authenticated = true)
    {
        var claims = new List<Claim>
        {
            new("sAMAccountName", account),
            new("name", account.ToUpperInvariant())
        };

        if (hr)
        {
            claims.Add(new Claim("groups", "CN=Portal-HR,OU=Groups,DC=cubacorp,DC=example"));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, authenticated ? "oidc" : null));
    }

    [Fact]
    public async Task ResolveCaller_returns_the_account_and_the_HR_level_of_an_HR_group_member()
    {
        var authorizer = new PortalAuthorizer(Options());

        var caller = await authorizer.ResolveCallerAsync(Principal("lgomez", hr: true));

        Assert.Equal("lgomez", caller.SamAccountName);
        Assert.True(caller.IsHrAdministrator);
    }

    [Fact]
    public async Task ResolveCaller_returns_an_employee_level_for_a_non_HR_member()
    {
        var authorizer = new PortalAuthorizer(Options());

        var caller = await authorizer.ResolveCallerAsync(Principal("mtorres", hr: false));

        Assert.Equal("mtorres", caller.SamAccountName);
        Assert.False(caller.IsHrAdministrator);
    }

    [Fact]
    public async Task ResolveCaller_falls_back_to_the_account_when_no_display_name_claim_exists()
    {
        var authorizer = new PortalAuthorizer(Options());
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim("sAMAccountName", "jperez") }, "oidc"));

        var caller = await authorizer.ResolveCallerAsync(principal);

        Assert.Equal("jperez", caller.DisplayName);
    }

    [Fact]
    public async Task ResolveCaller_refuses_an_unauthenticated_principal()
    {
        var authorizer = new PortalAuthorizer(Options());

        await Assert.ThrowsAsync<UnauthenticatedCallerException>(() =>
            authorizer.ResolveCallerAsync(Principal("lgomez", hr: true, authenticated: false)));
    }

    [Fact]
    public async Task ResolveCaller_refuses_a_session_without_an_account_claim()
    {
        var authorizer = new PortalAuthorizer(Options());
        var principal = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("name", "Nobody") }, "oidc"));

        await Assert.ThrowsAsync<UnauthenticatedCallerException>(() => authorizer.ResolveCallerAsync(principal));
    }

    [Fact]
    public async Task RequireHr_returns_the_caller_for_an_HR_member()
    {
        var authorizer = new PortalAuthorizer(Options());

        var caller = await authorizer.RequireHrAsync(Principal("lgomez", hr: true));

        Assert.True(caller.IsHrAdministrator);
    }

    [Fact]
    public async Task RequireHr_refuses_a_non_HR_caller_server_side()
    {
        var authorizer = new PortalAuthorizer(Options());

        await Assert.ThrowsAsync<HrAuthorisationException>(() =>
            authorizer.RequireHrAsync(Principal("mtorres", hr: false)));
    }

    [Fact]
    public async Task An_unconfigured_HR_group_grants_no_HR_level_at_all()
    {
        var options = Options();
        options.HrGroupClaimValue = string.Empty;
        var authorizer = new PortalAuthorizer(options);

        var caller = await authorizer.ResolveCallerAsync(Principal("lgomez", hr: true));

        Assert.False(caller.IsHrAdministrator);
    }
}

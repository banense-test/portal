namespace Portal.Api.Identity;

/// <summary>
/// CON-017: the OIDC client settings and the HR AD-group claim value are placeholder values
/// held in configuration. Infrastructure writes the real ones at deployment.
/// </summary>
public sealed class PortalIdentityOptions
{
    public string Issuer { get; set; } = string.Empty;

    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>The AD group claim value that grants the HR level (NFR-005).</summary>
    public string HrGroupClaimValue { get; set; } = string.Empty;

    /// <summary>The claim carrying the AD sAMAccountName (CON-009).</summary>
    public string AccountClaimType { get; set; } = "sAMAccountName";

    public string DisplayNameClaimType { get; set; } = "name";

    /// <summary>The claim carrying AD group membership.</summary>
    public string GroupClaimType { get; set; } = "groups";
}

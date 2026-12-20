namespace Portal.Api.Identity;

/// <summary>
/// The caller resolved from the authenticated session: the AD sAMAccountName (CON-009)
/// and the one authorisation bit the model has — HR AD group membership (NFR-005).
/// The worker category is never part of this decision.
/// </summary>
public sealed record Caller
{
    public string SamAccountName { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public bool IsHrAdministrator { get; init; }
}

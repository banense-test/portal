namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// One entry read from Active Directory over LDAP (INT-009). Read-through and never stored:
/// the six employee fields live in AD only (CON-006, CON-007). An attribute that is absent
/// in AD stays null — an absent value is empty, never a zero and never a default (R001).
/// </summary>
public sealed record AdUserRecord
{
    /// <summary>
    /// The AD user id the portal keys the worker-category link on (CON-007): the
    /// sAMAccountName — the only identifier guaranteed populated and unique in all
    /// three offices (CON-009).
    /// </summary>
    public string AdUserId { get; init; } = string.Empty;

    /// <summary>CON-009: the network login, written into the CSV export EmployeeId as-is.</summary>
    public string SamAccountName => AdUserId;

    public string DisplayName { get; init; } = string.Empty;

    public string? JobTitle { get; init; }

    public string? Department { get; init; }

    public string? Office { get; init; }

    public string? Email { get; init; }

    public string? Extension { get; init; }
}

namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// The criteria of one LDAP read. Each criterion is pushed into the LDAP filter
/// server-side — the read never enumerates the directory and filters in memory (SS-09).
/// </summary>
public sealed record AdSearchQuery
{
    /// <summary>Matches displayName, cn or sAMAccountName.</summary>
    public string? Name { get; init; }

    public string? Department { get; init; }

    public string? Office { get; init; }

    /// <summary>Resolve a known set of accounts by AD user id — used by the CSV export (UC-009).</summary>
    public IReadOnlyCollection<string>? Accounts { get; init; }
}

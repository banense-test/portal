namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// INT-009 ADDirectoryRead — offered by COMP-010 AD Directory Gateway.
/// The only interface that reaches Active Directory: read only, never writes (CON-006),
/// settings come from configuration placeholders (CON-017).
/// </summary>
public interface IADDirectoryRead
{
    /// <summary>
    /// Read the six AD-owned fields for the entries matching the query. An attribute
    /// absent in AD comes back null — never a default value (R001, CON-006).
    /// </summary>
    Task<IReadOnlyList<AdUserRecord>> ReadEmployeesAsync(AdSearchQuery query, CancellationToken cancellationToken = default);

    /// <summary>Read the AD group names of one account — the input to the two-level model (NFR-005).</summary>
    Task<IReadOnlySet<string>> ReadGroupMembershipAsync(string account, CancellationToken cancellationToken = default);
}

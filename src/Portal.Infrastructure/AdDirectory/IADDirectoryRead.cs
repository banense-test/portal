namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// INT-009 ADDirectoryRead — offered by COMP-010 AD Directory Gateway.
/// The only interface that reaches Active Directory: read only, never writes (CON-006),
/// settings come from configuration placeholders (CON-017). One operation only: the six
/// AD-owned employee fields. Group membership is not read here — the HR level comes from
/// the AD group claim of the authenticated session (NFR-005, SS-02, INT-007).
/// </summary>
public interface IADDirectoryRead
{
    /// <summary>
    /// Read the six AD-owned fields for the entries matching the query. An attribute
    /// absent in AD comes back null — never a default value (R001, CON-006).
    /// </summary>
    Task<IReadOnlyList<AdUserRecord>> ReadEmployeesAsync(AdSearchQuery query, CancellationToken cancellationToken = default);
}

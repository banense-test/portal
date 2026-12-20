using Portal.Domain.Directory;

namespace Portal.Api.Directory;

/// <summary>
/// CLS-020 DirectoryEntry — the read-through projection of one colleague: the six
/// AD-owned fields plus the category. Never stored: CON-006 keeps the six fields in AD
/// only and CON-007 keeps the only portal-owned person record to the category link.
/// An absent attribute is null — empty on screen, never a default (R001, CON-005).
/// </summary>
public sealed record DirectoryEntry
{
    /// <summary>The AD user id (sAMAccountName) — the key the category control acts on (CON-007, CON-009).</summary>
    public string AdUserId { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? JobTitle { get; init; }

    public string? Department { get; init; }

    public string? Office { get; init; }

    public string? Email { get; init; }

    public string? Extension { get; init; }

    public WorkerCategory? Category { get; init; }
}

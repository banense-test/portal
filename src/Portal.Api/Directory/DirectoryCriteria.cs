using Portal.Domain.Directory;

namespace Portal.Api.Directory;

/// <summary>
/// The criteria of one directory search: a free-text criterion, an optional department,
/// an optional office and an optional worker-category filter (FR-007, UC-007).
/// </summary>
public sealed record DirectoryCriteria
{
    public string? Name { get; init; }

    public string? Department { get; init; }

    public string? Office { get; init; }

    public WorkerCategory? Category { get; init; }
}

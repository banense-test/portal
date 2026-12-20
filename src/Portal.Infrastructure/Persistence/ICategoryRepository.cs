using Portal.Domain.Directory;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// The worker-category link repository (INT-010 — the Categories repository of CLS-027 PortalStore).
/// The record family is the two-column link AD user id -> category and nothing else (CON-007).
/// </summary>
public interface ICategoryRepository
{
    /// <summary>Category per AD user id; an id with no link is absent from the map, never defaulted (CON-005).</summary>
    Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default);

    Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken cancellationToken = default);

    /// <summary>Remove the link — the worker still appears with a blank category (CON-005).</summary>
    Task RemoveAsync(string adUserId, CancellationToken cancellationToken = default);
}

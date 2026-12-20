using Portal.Domain.Directory;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// The read side of the worker-category link (INT-010 — the Categories repository of
/// CLS-027 PortalStore), TBL-003 worker_category_link. The record family is the two-column
/// link AD user id -> category and nothing else (CON-007). The assign and clear write path
/// belongs to the UC-008 increment that builds it through the audited transaction boundary
/// (INT-010 BeginTransactionAsync, INT-008 AppendAsync); it is not built here.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>Category per AD user id; an id with no link is absent from the map, never defaulted (CON-005).</summary>
    Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(
        IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default);
}

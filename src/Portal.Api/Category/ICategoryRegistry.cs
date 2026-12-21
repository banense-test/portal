using Portal.Domain.Directory;

namespace Portal.Api.Category;

/// <summary>
/// INT-006 CategoryRegistry — offered by COMP-007 Worker Category Registry.
/// The read operation the directory join uses (UC-007). The assign and clear
/// operations of the registry (UC-008) are added by the increment that builds
/// the category write path.
/// </summary>
public interface ICategoryRegistry
{
    /// <summary>
    /// The category per AD user id. An id with no link is absent from the map —
    /// never defaulted (CON-005, CON-007).
    /// </summary>
    Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(
        IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default);
}

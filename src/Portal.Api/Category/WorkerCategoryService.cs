using Portal.Domain.Directory;
using Portal.Infrastructure.Persistence;

namespace Portal.Api.Category;

/// <summary>
/// CLS-021 WorkerCategoryService — implements INT-006 for COMP-007 Worker Category Registry.
/// Reads the two-column link AD user id -> category (CON-007). An employee with no link
/// has no entry in the map: the category is blank, never defaulted (CON-005).
/// </summary>
public sealed class WorkerCategoryService : ICategoryRegistry
{
    private readonly ICategoryRepository _repository;

    public WorkerCategoryService(ICategoryRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(
        IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(adUserIds);

        if (adUserIds.Count == 0)
        {
            return new Dictionary<string, WorkerCategory>(StringComparer.Ordinal);
        }

        return await _repository.ReadAsync(adUserIds, cancellationToken).ConfigureAwait(false);
    }
}

using Portal.Domain.Directory;
using Portal.Infrastructure.Persistence;

namespace Portal.Tests.StandIns;

/// <summary>
/// Stand-in for the worker_category_link table: two columns, AD user id -> category.
/// An id with no link is absent from the map (CON-005, CON-007).
/// </summary>
public sealed class StandInCategoryRepository : ICategoryRepository
{
    private readonly Dictionary<string, WorkerCategory> _links;

    public StandInCategoryRepository(IDictionary<string, WorkerCategory>? links = null)
    {
        _links = links is null
            ? new Dictionary<string, WorkerCategory>(StringComparer.Ordinal)
            : new Dictionary<string, WorkerCategory>(links, StringComparer.Ordinal);
    }

    public Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(
        IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, WorkerCategory>(StringComparer.Ordinal);
        foreach (var id in adUserIds)
        {
            if (_links.TryGetValue(id, out var category))
            {
                result[id] = category;
            }
        }

        return Task.FromResult<IReadOnlyDictionary<string, WorkerCategory>>(result);
    }

    public Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken cancellationToken = default)
    {
        _links[adUserId] = category;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string adUserId, CancellationToken cancellationToken = default)
    {
        _links.Remove(adUserId);
        return Task.CompletedTask;
    }
}

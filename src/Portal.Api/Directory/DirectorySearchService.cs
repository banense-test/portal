using Portal.Api.Category;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;

namespace Portal.Api.Directory;

/// <summary>
/// CLS-019 DirectorySearchService — implements INT-005 for COMP-006 Directory Search.
/// Reads the six AD-owned fields through COMP-010, joins the worker category by AD user id
/// and applies the category filter. Nothing is written, nothing is cached (CON-006, AC-005).
/// An absent attribute stays null — never a default (R001).
/// </summary>
public sealed class DirectorySearchService : IDirectorySearch
{
    private readonly IADDirectoryRead _directory;
    private readonly ICategoryRegistry _categories;

    public DirectorySearchService(IADDirectoryRead directory, ICategoryRegistry categories)
    {
        _directory = directory ?? throw new ArgumentNullException(nameof(directory));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
    }

    public async Task<IReadOnlyList<DirectoryEntry>> SearchAsync(
        DirectoryCriteria criteria, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var query = new AdSearchQuery
        {
            Name = criteria.Name,
            Department = criteria.Department,
            Office = criteria.Office
        };

        var records = await _directory.ReadEmployeesAsync(query, cancellationToken).ConfigureAwait(false);

        var ids = records.Select(record => record.AdUserId).ToHashSet(StringComparer.Ordinal);
        var categories = ids.Count == 0
            ? new Dictionary<string, WorkerCategory>(StringComparer.Ordinal)
            : await _categories.ReadAsync(ids, cancellationToken).ConfigureAwait(false);

        var entries = new List<DirectoryEntry>(records.Count);
        foreach (var record in records)
        {
            WorkerCategory? category = categories.TryGetValue(record.AdUserId, out var found) ? found : null;

            // CON-005: an entry with no category never matches a category filter.
            if (criteria.Category is { } filter && category != filter)
            {
                continue;
            }

            entries.Add(new DirectoryEntry
            {
                AdUserId = record.AdUserId,
                Name = record.DisplayName,
                JobTitle = record.JobTitle,
                Department = record.Department,
                Office = record.Office,
                Email = record.Email,
                Extension = record.Extension,
                Category = category
            });
        }

        return entries;
    }
}

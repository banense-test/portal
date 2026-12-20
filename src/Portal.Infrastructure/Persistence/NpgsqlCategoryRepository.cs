using Npgsql;
using Portal.Domain.Directory;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// The read side of TBL-003 worker_category_link on PostgreSQL 18 (CON-013). Two columns
/// only: ad_user_id and category (CON-007). Explicit SQL through Npgsql — no ORM, no cache:
/// a cached copy of anything about an employee is what CON-006 forbids. The write path
/// (UC-008) is not part of this increment (Implementation Model#F5).
/// </summary>
public sealed class NpgsqlCategoryRepository : ICategoryRepository
{
    private readonly PortalStoreOptions _options;

    public NpgsqlCategoryRepository(PortalStoreOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<IReadOnlyDictionary<string, WorkerCategory>> ReadAsync(
        IReadOnlySet<string> adUserIds, CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, WorkerCategory>(StringComparer.Ordinal);
        if (adUserIds.Count == 0)
        {
            return result;
        }

        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            "SELECT ad_user_id, category FROM worker_category_link WHERE ad_user_id = ANY(@ids)", connection);
        command.Parameters.AddWithValue("ids", adUserIds.ToArray());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            if (WorkerCategoryList.TryParse(reader.GetString(1), out var category))
            {
                result[reader.GetString(0)] = category;
            }
        }

        return result;
    }
}

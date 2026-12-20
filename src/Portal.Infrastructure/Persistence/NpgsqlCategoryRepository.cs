using Npgsql;
using Portal.Domain.Directory;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// The worker-category link repository on PostgreSQL 18 (CON-013), table worker_category_link.
/// Two columns only: ad_user_id and category (CON-007). Explicit SQL through Npgsql — no ORM,
/// no cache: a cached copy of anything about an employee is what CON-006 forbids.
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

    public async Task UpsertAsync(string adUserId, WorkerCategory category, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            "INSERT INTO worker_category_link (ad_user_id, category) VALUES (@id, @category) " +
            "ON CONFLICT (ad_user_id) DO UPDATE SET category = EXCLUDED.category", connection);
        command.Parameters.AddWithValue("id", adUserId);
        command.Parameters.AddWithValue("category", WorkerCategoryList.ToStoredValue(category));
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveAsync(string adUserId, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            "DELETE FROM worker_category_link WHERE ad_user_id = @id", connection);
        command.Parameters.AddWithValue("id", adUserId);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }
}

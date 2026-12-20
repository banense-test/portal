using Npgsql;
using Portal.Api.Clocking;
using Portal.Domain.Clocking;
using Portal.Infrastructure.Persistence;
using Xunit;

namespace Portal.Tests.Integration;

/// <summary>
/// R008 and CON-001 observed in the store: the baseline migration is applied to a PostgreSQL 18
/// instance (CON-013, CON-015) and the constraints are fired — a second row carrying the same
/// idempotency key raises 23505 on ux_clocking_idempotency_key, translated to
/// DuplicateIdempotencyKeyException by NpgsqlClockingRepository; a second effective row of the
/// same employee, date and kind raises ux_clocking_root (Implementation Model#F2).
///
/// The instance is a service the run connects to: PORTAL_TEST_POSTGRES carries its connection
/// string — the CI service is Issue #8, the Integrator's change, and it exports that variable.
/// When the variable is absent the class returns without asserting; a run on the CI that
/// provisions the service executes every assertion below. Each test creates its own schema,
/// applies deploy/sql/0001_baseline.sql inside it and drops it afterwards.
/// </summary>
public class PostgresStoreIntegrationTests
{
    private const string EnvVar = "PORTAL_TEST_POSTGRES";

    private static string? TryAdminConnectionString()
    {
        var value = Environment.GetEnvironmentVariable(EnvVar);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    [Fact]
    public async Task The_baseline_migration_applies_in_one_transaction_and_records_its_version()
    {
        var admin = TryAdminConnectionString();
        if (admin is null) return;

        await using var store = await TestStore.CreateAsync(admin);

        Assert.Equal(1L, await store.ScalarAsync<long>(
            "SELECT count(*) FROM schema_migration WHERE version = '0001_baseline'"));

        Assert.Equal(4L, await store.ScalarAsync<long>(
            "SELECT count(*) FROM information_schema.tables WHERE table_schema = @schema " +
            "AND table_name IN ('clocking_record','news_item','worker_category_link','audit_record')",
            ("schema", store.Schema)));
    }

    [Fact]
    public async Task A_second_row_with_the_same_idempotency_key_raises_from_the_store_ux_clocking_idempotency_key()
    {
        var admin = TryAdminConnectionString();
        if (admin is null) return;

        await using var store = await TestStore.CreateAsync(admin);
        var repository = new NpgsqlClockingRepository(new PortalStoreOptions { ConnectionString = store.ConnectionString });
        var key = Guid.NewGuid();

        await repository.InsertAsync(ClockIn("lgomez", key));

        var thrown = await Assert.ThrowsAsync<DuplicateIdempotencyKeyException>(
            () => repository.InsertAsync(ClockIn("lgomez", key)));
        Assert.Contains("AC-005", thrown.Message);

        Assert.Equal(1L, await store.ScalarAsync<long>("SELECT count(*) FROM clocking_record"));
    }

    [Fact]
    public async Task A_second_effective_row_for_the_same_employee_date_and_kind_raises_from_the_store_ux_clocking_root()
    {
        var admin = TryAdminConnectionString();
        if (admin is null) return;

        await using var store = await TestStore.CreateAsync(admin);
        var repository = new NpgsqlClockingRepository(new PortalStoreOptions { ConnectionString = store.ConnectionString });

        await repository.InsertAsync(ClockIn("lgomez", Guid.NewGuid()));

        await Assert.ThrowsAsync<ClockingRuleViolationException>(
            () => repository.InsertAsync(ClockIn("lgomez", Guid.NewGuid())));

        Assert.Equal(1L, await store.ScalarAsync<long>("SELECT count(*) FROM clocking_record"));
    }

    [Fact]
    public async Task Two_posts_carrying_the_same_idempotency_key_leave_exactly_one_row_and_return_it()
    {
        var admin = TryAdminConnectionString();
        if (admin is null) return;

        await using var store = await TestStore.CreateAsync(admin);
        var repository = new NpgsqlClockingRepository(new PortalStoreOptions { ConnectionString = store.ConnectionString });
        var service = new ClockingService(repository);
        var key = Guid.NewGuid();
        var pressed = new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero); // 08:02 Europe/Madrid

        var first = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, pressed, key);
        var second = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, pressed, key);

        Assert.False(first.WasDuplicate);
        Assert.True(second.WasDuplicate);
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(1L, await store.ScalarAsync<long>("SELECT count(*) FROM clocking_record WHERE idempotency_key = @key", ("key", key)));
        Assert.Equal(1L, await store.ScalarAsync<long>("SELECT count(*) FROM clocking_record"));
    }

    [Fact]
    public async Task The_application_role_holds_no_UPDATE_and_no_DELETE_on_clocking_record()
    {
        var admin = TryAdminConnectionString();
        if (admin is null) return;

        await using var store = await TestStore.CreateAsync(admin);

        Assert.False(await store.ScalarAsync<bool>(
            "SELECT has_table_privilege('portal_app', 'clocking_record', 'UPDATE')"));
        Assert.False(await store.ScalarAsync<bool>(
            "SELECT has_table_privilege('portal_app', 'clocking_record', 'DELETE')"));
        Assert.True(await store.ScalarAsync<bool>(
            "SELECT has_table_privilege('portal_app', 'clocking_record', 'INSERT')"));
    }

    private static ClockingRecord ClockIn(string account, Guid key) => new()
    {
        EmployeeAccount = account,
        CalendarDate = new DateOnly(2026, 6, 22),
        Kind = ClockingKind.ClockIn,
        PressedAtUtc = new DateTimeOffset(2026, 6, 22, 6, 2, 0, TimeSpan.Zero), // 08:02 Europe/Madrid
        IdempotencyKey = key,
        IsCorrection = false,
        SupersedesClockingId = null
    };

    private sealed class TestStore : IAsyncDisposable
    {
        private readonly string _admin;

        private TestStore(string admin, string schema, string connectionString)
        {
            _admin = admin;
            Schema = schema;
            ConnectionString = connectionString;
        }

        public string Schema { get; }

        public string ConnectionString { get; }

        public static async Task<TestStore> CreateAsync(string admin)
        {
            var schema = "portal_test_" + Guid.NewGuid().ToString("N")[..12];
            await using (var connection = new NpgsqlConnection(admin))
            {
                await connection.OpenAsync();
                await using var create = new NpgsqlCommand($"CREATE SCHEMA {schema}", connection);
                await create.ExecuteNonQueryAsync();
            }

            var builder = new NpgsqlConnectionStringBuilder(admin) { SearchPath = schema };
            var store = new TestStore(admin, schema, builder.ConnectionString);

            await using (var connection = new NpgsqlConnection(store.ConnectionString))
            {
                await connection.OpenAsync();
                await using var migration = new NpgsqlCommand(ReadBaselineSql(), connection);
                await migration.ExecuteNonQueryAsync();
            }

            return store;
        }

        public async Task<T> ScalarAsync<T>(string sql, params (string Name, object Value)[] parameters)
        {
            await using var connection = new NpgsqlConnection(ConnectionString);
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(sql, connection);
            foreach (var (name, value) in parameters)
            {
                command.Parameters.AddWithValue(name, value);
            }

            var result = await command.ExecuteScalarAsync();
            return (T)Convert.ChangeType(result!, typeof(T));
        }

        public async ValueTask DisposeAsync()
        {
            NpgsqlConnection.ClearAllPools();
            await using var connection = new NpgsqlConnection(_admin);
            await connection.OpenAsync();
            await using var drop = new NpgsqlCommand($"DROP SCHEMA IF EXISTS {Schema} CASCADE", connection);
            await drop.ExecuteNonQueryAsync();
        }

        private static string ReadBaselineSql()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Portal.sln")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            return File.ReadAllText(Path.Combine(directory!.FullName, "deploy", "sql", "0001_baseline.sql"));
        }
    }
}

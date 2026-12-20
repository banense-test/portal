using Npgsql;
using Portal.Domain.Clocking;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// TBL-001 clocking_record on PostgreSQL 18 (CON-013) through explicit SQL over Npgsql.
/// No ORM, no cache, no update, no delete (CON-002). The uniqueness of the idempotency key
/// and the one-effective-row-per-day rule are store constraints; this class translates a
/// unique violation into the domain exception the service answers with (ADR-004, R008).
/// </summary>
public sealed class NpgsqlClockingRepository : IClockingRepository
{
    internal const string SqlStateUniqueViolation = "23505";
    internal const string ConstraintIdempotencyKey = "ux_clocking_idempotency_key";
    internal const string ConstraintRoot = "ux_clocking_root";
    internal const string ConstraintSupersedes = "ux_clocking_supersedes";

    private const string SelectColumns =
        "clocking_id, employee_account, calendar_date, kind, pressed_at_utc, idempotency_key, is_correction, supersedes_clocking_id";

    private readonly PortalStoreOptions _options;

    public NpgsqlClockingRepository(PortalStoreOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public async Task<ClockingRecord?> FindEffectiveAsync(
        string account, DateOnly calendarDate, ClockingKind kind, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            $"SELECT {SelectColumns} FROM clocking_record c " +
            "WHERE c.employee_account = @account AND c.calendar_date = @date AND c.kind = @kind " +
            "AND NOT EXISTS (SELECT 1 FROM clocking_record s WHERE s.supersedes_clocking_id = c.clocking_id) " +
            "ORDER BY c.clocking_id DESC LIMIT 1", connection);
        command.Parameters.AddWithValue("account", account);
        command.Parameters.AddWithValue("date", calendarDate);
        command.Parameters.AddWithValue("kind", ClockingKindList.ToStoredValue(kind));

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(cancellationToken).ConfigureAwait(false) ? Map(reader) : null;
    }

    public async Task<ClockingRecord?> FindByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            $"SELECT {SelectColumns} FROM clocking_record WHERE idempotency_key = @key", connection);
        command.Parameters.AddWithValue("key", idempotencyKey);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(cancellationToken).ConfigureAwait(false) ? Map(reader) : null;
    }

    public Task<IReadOnlyList<ClockingRecord>> FindByAccountMonthAsync(
        string account, int year, int month, CancellationToken cancellationToken = default)
        => ReadMonthAsync(account, year, month, cancellationToken);

    public Task<IReadOnlyList<ClockingRecord>> FindByMadridMonthAsync(
        int year, int month, CancellationToken cancellationToken = default)
        => ReadMonthAsync(null, year, month, cancellationToken);

    public async Task<long> InsertAsync(ClockingRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            "INSERT INTO clocking_record " +
            "(employee_account, calendar_date, kind, pressed_at_utc, idempotency_key, is_correction, supersedes_clocking_id) " +
            "VALUES (@account, @date, @kind, @pressed, @key, @correction, @supersedes) " +
            "RETURNING clocking_id", connection);
        command.Parameters.AddWithValue("account", record.EmployeeAccount);
        command.Parameters.AddWithValue("date", record.CalendarDate);
        command.Parameters.AddWithValue("kind", ClockingKindList.ToStoredValue(record.Kind));
        command.Parameters.AddWithValue("pressed", record.PressedAtUtc.ToUniversalTime());
        command.Parameters.AddWithValue("key", (object?)record.IdempotencyKey ?? DBNull.Value);
        command.Parameters.AddWithValue("correction", record.IsCorrection);
        command.Parameters.AddWithValue("supersedes", (object?)record.SupersedesClockingId ?? DBNull.Value);

        try
        {
            return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false));
        }
        catch (PostgresException exception) when (exception.SqlState == SqlStateUniqueViolation)
        {
            throw Translate(exception);
        }
    }

    /// <summary>
    /// Translate a unique violation of TBL-001 into the domain exception for the constraint
    /// that fired — the idempotency key (AC-005), the one effective row per day (CON-001),
    /// or the single supersession (SS-12).
    /// </summary>
    internal static Exception Translate(PostgresException exception)
    {
        var constraint = exception.ConstraintName ?? string.Empty;

        if (string.Equals(constraint, ConstraintIdempotencyKey, StringComparison.Ordinal))
        {
            return new DuplicateIdempotencyKeyException(
                "AC-005: the idempotency key already produced a clocking row — the press is a no-op.");
        }

        if (string.Equals(constraint, ConstraintRoot, StringComparison.Ordinal))
        {
            return new ClockingRuleViolationException(
                "CON-001: the calendar day already carries an effective row of that kind.");
        }

        if (string.Equals(constraint, ConstraintSupersedes, StringComparison.Ordinal))
        {
            return new ClockingRuleViolationException(
                "SS-12: that clocking row has already been superseded.");
        }

        return exception;
    }

    private async Task<IReadOnlyList<ClockingRecord>> ReadMonthAsync(
        string? account, int year, int month, CancellationToken cancellationToken)
    {
        var (first, last) = ClockingDay.MonthWindow(year, month);

        await using var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var command = new NpgsqlCommand(
            $"SELECT {SelectColumns} FROM clocking_record " +
            "WHERE calendar_date >= @first AND calendar_date <= @last " +
            (account is null ? string.Empty : "AND employee_account = @account ") +
            "ORDER BY calendar_date, employee_account, clocking_id", connection);
        command.Parameters.AddWithValue("first", first);
        command.Parameters.AddWithValue("last", last);
        if (account is not null)
        {
            command.Parameters.AddWithValue("account", account);
        }

        var rows = new List<ClockingRecord>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            rows.Add(Map(reader));
        }

        return rows;
    }

    private static ClockingRecord Map(NpgsqlDataReader reader)
    {
        var kindText = reader.GetString(3);
        ClockingKindList.TryParse(kindText, out var kind);

        return new ClockingRecord
        {
            Id = reader.GetInt64(0),
            EmployeeAccount = reader.GetString(1),
            CalendarDate = reader.GetFieldValue<DateOnly>(2),
            Kind = kind,
            PressedAtUtc = reader.GetFieldValue<DateTimeOffset>(4).ToUniversalTime(),
            IdempotencyKey = reader.IsDBNull(5) ? null : reader.GetFieldValue<Guid>(5),
            IsCorrection = reader.GetBoolean(6),
            SupersedesClockingId = reader.IsDBNull(7) ? null : reader.GetInt64(7)
        };
    }
}

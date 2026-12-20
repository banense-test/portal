using Portal.Api.Clocking;
using Portal.Domain.Clocking;
using Portal.Infrastructure.Persistence;
using Portal.Tests.StandIns;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// Black-box and white-box coverage of CLS-012 ClockingService (COMP-002, INT-001) and the
/// R008 acceptance criterion: two POSTs carrying the same idempotency key leave exactly one
/// clocking row, the repeated POST returns the stored row and writes nothing, and the day
/// still carries at most one effective clock-in and one clock-out (AC-005, CON-001).
/// </summary>
public class ClockingServiceTests
{
    // 2026-06-22 08:02 Europe/Madrid (UTC+2) — the declared example date (FR-009).
    private static readonly DateTimeOffset PressTime = new(2026, 6, 22, 6, 2, 0, TimeSpan.Zero);

    private static readonly Guid PressKey = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff");

    private static ClockingService CreateService(IClockingRepository store, DateTimeOffset? nowUtc = null)
        => new(store, new FixedTimeProvider(nowUtc ?? PressTime));

    // --- Black-box: the specification of UC-001 and the R008 acceptance criterion ---

    [Fact]
    public async Task First_press_is_stored_with_the_client_timestamp_and_the_key()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        var recorded = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, PressKey);

        Assert.False(recorded.WasDuplicate);
        Assert.Equal(PressTime, recorded.PressedAtUtc);
        Assert.Equal(new DateOnly(2026, 6, 22), recorded.CalendarDate);
        Assert.Equal(1, store.RowCount);

        var row = Assert.Single(store.Rows);
        Assert.Equal("lgomez", row.EmployeeAccount);
        Assert.Equal(PressKey, row.IdempotencyKey);
        Assert.False(row.IsCorrection);
        Assert.Null(row.SupersedesClockingId);
    }

    [Fact]
    public async Task Same_idempotency_key_twice_leaves_one_row_and_returns_the_stored_row()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        var first = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, PressKey);
        var second = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, PressKey);

        Assert.Equal(1, store.RowCount);
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(first.PressedAtUtc, second.PressedAtUtc);
        Assert.False(first.WasDuplicate);
        Assert.True(second.WasDuplicate);
    }

    [Fact]
    public async Task A_retry_with_a_later_receipt_time_still_reports_the_press_time_and_writes_nothing()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        var first = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, PressKey);
        var retry = await service.RecordPressAsync(
            "lgomez", ClockingKind.ClockIn, PressTime.AddMinutes(3), PressKey);

        Assert.Equal(1, store.RowCount);
        Assert.Equal(first.PressedAtUtc, retry.PressedAtUtc);
        Assert.True(retry.WasDuplicate);
        Assert.Equal(PressTime, Assert.Single(store.Rows).PressedAtUtc);
    }

    [Fact]
    public async Task The_calendar_date_is_the_Madrid_date_of_the_press_not_the_UTC_date()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        // 23:30 UTC on 21 June is 01:30 on 22 June in Europe/Madrid (UTC+2).
        var latePress = new DateTimeOffset(2026, 6, 21, 23, 30, 0, TimeSpan.Zero);

        var recorded = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, latePress, Guid.NewGuid());

        Assert.Equal(new DateOnly(2026, 6, 22), recorded.CalendarDate);
        Assert.Equal(latePress, recorded.PressedAtUtc);
    }

    [Fact]
    public async Task A_second_clock_in_on_the_same_calendar_date_is_refused_and_writes_nothing()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, Guid.NewGuid());

        await Assert.ThrowsAsync<ClockingRuleViolationException>(() =>
            service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime.AddHours(1), Guid.NewGuid()));

        Assert.Equal(1, store.RowCount);
    }

    [Fact]
    public async Task A_clock_out_without_a_clock_in_on_that_date_is_refused()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await Assert.ThrowsAsync<ClockingRuleViolationException>(() =>
            service.RecordPressAsync("lgomez", ClockingKind.ClockOut, PressTime, Guid.NewGuid()));

        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task A_clock_out_after_a_clock_in_is_stored_and_completes_the_day()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, Guid.NewGuid());
        var clockOut = await service.RecordPressAsync(
            "lgomez", ClockingKind.ClockOut, PressTime.AddHours(9), Guid.NewGuid());

        Assert.False(clockOut.WasDuplicate);
        Assert.Equal(2, store.RowCount);

        var status = await service.TodayStatusAsync("lgomez");
        Assert.True(status.IsComplete);
        Assert.Equal(PressTime, status.ClockInAtUtc);
        Assert.Equal(PressTime.AddHours(9), status.ClockOutAtUtc);
    }

    [Fact]
    public async Task Today_status_reports_an_open_day_before_the_clock_out()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, Guid.NewGuid());

        var status = await service.TodayStatusAsync("lgomez");

        Assert.False(status.IsComplete);
        Assert.NotNull(status.ClockInAtUtc);
        Assert.Null(status.ClockOutAtUtc);
        Assert.Equal(new DateOnly(2026, 6, 22), status.CalendarDate);
    }

    [Fact]
    public async Task Today_status_reports_a_day_with_no_clocking_as_open()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        var status = await service.TodayStatusAsync("mtorres");

        Assert.False(status.IsComplete);
        Assert.Null(status.ClockInAtUtc);
        Assert.Null(status.ClockOutAtUtc);
    }

    [Fact]
    public async Task Current_month_history_returns_only_the_callers_own_rows_of_that_month()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, Guid.NewGuid());
        await service.RecordPressAsync("mtorres", ClockingKind.ClockIn, PressTime, Guid.NewGuid());
        await service.RecordPressAsync(
            "lgomez", ClockingKind.ClockIn, new DateTimeOffset(2026, 7, 1, 6, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var june = await service.CurrentMonthHistoryAsync("lgomez", 2026, 6);

        var only = Assert.Single(june);
        Assert.Equal("lgomez", only.EmployeeAccount);
        Assert.Equal(new DateOnly(2026, 6, 22), only.CalendarDate);
    }

    [Fact]
    public async Task A_press_with_an_empty_idempotency_key_is_refused()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, Guid.Empty));

        Assert.Equal(0, store.RowCount);
    }

    [Fact]
    public async Task A_press_with_a_blank_account_is_refused()
    {
        var store = new StandInClockingRepository();
        var service = CreateService(store);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.RecordPressAsync("  ", ClockingKind.ClockIn, PressTime, Guid.NewGuid()));
    }

    // --- White-box: the concurrent-insert branch and the store constraint mapping ---

    [Fact]
    public async Task When_a_concurrent_copy_of_the_press_wins_the_insert_the_stored_row_is_returned()
    {
        var store = new StandInClockingRepository();
        var winning = new ClockingRecord
        {
            EmployeeAccount = "lgomez",
            CalendarDate = new DateOnly(2026, 6, 22),
            Kind = ClockingKind.ClockIn,
            PressedAtUtc = PressTime,
            IdempotencyKey = PressKey,
            IsCorrection = false
        };
        await store.InsertAsync(winning);

        var racing = new RacingPressRepository(store);
        var service = CreateService(racing);

        var answer = await service.RecordPressAsync("lgomez", ClockingKind.ClockIn, PressTime, PressKey);

        Assert.True(answer.WasDuplicate);
        Assert.Equal(winning.Id, answer.Id);
        Assert.Equal(1, store.RowCount);
        Assert.Equal(1, racing.InsertAttempts);
    }

    [Fact]
    public void The_store_constraint_for_the_idempotency_key_maps_to_the_duplicate_exception()
    {
        var mapped = NpgsqlClockingRepository.Translate(
            new Npgsql.PostgresException("duplicate key", "ERROR", "ERROR", "23505",
                constraintName: NpgsqlClockingRepository.ConstraintIdempotencyKey));

        Assert.IsType<DuplicateIdempotencyKeyException>(mapped);
    }

    [Fact]
    public void The_store_constraint_for_the_effective_day_row_maps_to_the_rule_violation()
    {
        var mapped = NpgsqlClockingRepository.Translate(
            new Npgsql.PostgresException("duplicate key", "ERROR", "ERROR", "23505",
                constraintName: NpgsqlClockingRepository.ConstraintRoot));

        Assert.IsType<ClockingRuleViolationException>(mapped);
    }

    [Fact]
    public void An_unrelated_unique_violation_is_not_swallowed()
    {
        var original = new Npgsql.PostgresException("duplicate key", "ERROR", "ERROR", "23505",
            constraintName: "some_other_unique_index");

        var mapped = NpgsqlClockingRepository.Translate(original);

        Assert.Same(original, mapped);
    }

    [Theory]
    [InlineData(ClockingKind.ClockIn, "ClockIn")]
    [InlineData(ClockingKind.ClockOut, "ClockOut")]
    public void Clocking_kind_stored_text_matches_the_check_constraint(ClockingKind kind, string expected)
    {
        Assert.Equal(expected, ClockingKindList.ToStoredValue(kind));
        Assert.True(ClockingKindList.TryParse(expected, out var parsed));
        Assert.Equal(kind, parsed);
    }

    [Fact]
    public void Clocking_kind_refuses_an_unknown_value()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ClockingKindList.ToStoredValue((ClockingKind)42));
        Assert.False(ClockingKindList.TryParse("Lunch", out _));
    }

    [Fact]
    public void Month_window_runs_from_the_first_to_the_last_calendar_date()
    {
        var (first, last) = ClockingDay.MonthWindow(2026, 6);

        Assert.Equal(new DateOnly(2026, 6, 1), first);
        Assert.Equal(new DateOnly(2026, 6, 30), last);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }

    /// <summary>
    /// Simulates the race AC-005 allows: a second copy of the same press passes the
    /// pre-checks on an empty day, loses the insert to a concurrent winner, and must
    /// then answer with the winner's row.
    /// </summary>
    private sealed class RacingPressRepository : IClockingRepository
    {
        private readonly StandInClockingRepository _inner;
        private bool _lookupAnswered;

        public RacingPressRepository(StandInClockingRepository inner) => _inner = inner;

        public int InsertAttempts { get; private set; }

        public async Task<ClockingRecord?> FindByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
        {
            if (!_lookupAnswered)
            {
                _lookupAnswered = true;
                return null; // the pre-check of the losing press saw nothing
            }

            return await _inner.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        }

        public Task<ClockingRecord?> FindEffectiveAsync(
            string account, DateOnly calendarDate, ClockingKind kind, CancellationToken cancellationToken = default)
            => Task.FromResult<ClockingRecord?>(null); // the losing press saw an empty day

        public Task<IReadOnlyList<ClockingRecord>> FindByAccountMonthAsync(
            string account, int year, int month, CancellationToken cancellationToken = default)
            => _inner.FindByAccountMonthAsync(account, year, month, cancellationToken);

        public Task<IReadOnlyList<ClockingRecord>> FindByMadridMonthAsync(
            int year, int month, CancellationToken cancellationToken = default)
            => _inner.FindByMadridMonthAsync(year, month, cancellationToken);

        public Task<long> InsertAsync(ClockingRecord record, CancellationToken cancellationToken = default)
        {
            InsertAttempts++;
            throw new DuplicateIdempotencyKeyException(
                "AC-005: a concurrent copy of the press already produced a clocking row.");
        }
    }
}

using Portal.Domain.Clocking;
using Portal.Infrastructure.Persistence;

namespace Portal.Tests.StandIns;

/// <summary>
/// Stand-in for TBL-001 clocking_record. It carries the three store invariants the
/// baseline schema holds — unique idempotency key (AC-005), one effective row per
/// employee, date and kind (CON-001), single supersession (SS-12) — and, like the real
/// repository, offers no update and no delete (CON-002).
/// </summary>
public sealed class StandInClockingRepository : IClockingRepository
{
    private readonly List<ClockingRecord> _rows = new();
    private long _nextId = 1;

    public int RowCount => _rows.Count;

    public IReadOnlyList<ClockingRecord> Rows => _rows;

    public Task<ClockingRecord?> FindByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.FirstOrDefault(r => r.IdempotencyKey == idempotencyKey));

    public Task<ClockingRecord?> FindEffectiveAsync(
        string account, DateOnly calendarDate, ClockingKind kind, CancellationToken cancellationToken = default)
    {
        var superseded = _rows
            .Where(r => r.SupersedesClockingId is not null)
            .Select(r => r.SupersedesClockingId!.Value)
            .ToHashSet();

        var effective = _rows
            .Where(r => r.EmployeeAccount == account
                        && r.CalendarDate == calendarDate
                        && r.Kind == kind
                        && !superseded.Contains(r.Id))
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

        return Task.FromResult(effective);
    }

    public Task<IReadOnlyList<ClockingRecord>> FindByAccountMonthAsync(
        string account, int year, int month, CancellationToken cancellationToken = default)
    {
        var (first, last) = ClockingDay.MonthWindow(year, month);
        IReadOnlyList<ClockingRecord> rows = _rows
            .Where(r => r.EmployeeAccount == account && r.CalendarDate >= first && r.CalendarDate <= last)
            .OrderBy(r => r.CalendarDate)
            .ThenBy(r => r.Id)
            .ToList();

        return Task.FromResult(rows);
    }

    public Task<IReadOnlyList<ClockingRecord>> FindByMadridMonthAsync(
        int year, int month, CancellationToken cancellationToken = default)
    {
        var (first, last) = ClockingDay.MonthWindow(year, month);
        IReadOnlyList<ClockingRecord> rows = _rows
            .Where(r => r.CalendarDate >= first && r.CalendarDate <= last)
            .OrderBy(r => r.CalendarDate)
            .ThenBy(r => r.EmployeeAccount)
            .ThenBy(r => r.Id)
            .ToList();

        return Task.FromResult(rows);
    }

    public Task<long> InsertAsync(ClockingRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (record.IdempotencyKey is { } key && _rows.Any(r => r.IdempotencyKey == key))
        {
            throw new DuplicateIdempotencyKeyException(
                "AC-005: the idempotency key already produced a clocking row.");
        }

        if (record.SupersedesClockingId is null && _rows.Any(r =>
                r.EmployeeAccount == record.EmployeeAccount
                && r.CalendarDate == record.CalendarDate
                && r.Kind == record.Kind
                && r.SupersedesClockingId is null))
        {
            throw new ClockingRuleViolationException(
                "CON-001: the calendar day already carries an effective row of that kind.");
        }

        var id = _nextId++;
        record.Id = id;
        _rows.Add(record);
        return Task.FromResult(id);
    }
}

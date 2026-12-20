using Portal.Domain.Clocking;

namespace Portal.Infrastructure.Persistence;

/// <summary>
/// The clocking record family of CLS-027 PortalStore (INT-010) — TBL-001 clocking_record.
/// Append only: there is no update and no delete operation, because the original row is
/// never overwritten in place and never deleted (CON-002).
/// </summary>
public interface IClockingRepository
{
    /// <summary>The row of that employee, date and kind which no other row supersedes (CON-001, SS-12).</summary>
    Task<ClockingRecord?> FindEffectiveAsync(string account, DateOnly calendarDate, ClockingKind kind, CancellationToken cancellationToken = default);

    /// <summary>The row an idempotency key produced — the answer to a repeated press (AC-005).</summary>
    Task<ClockingRecord?> FindByIdempotencyKeyAsync(Guid idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>One employee's clockings of a calendar month, in Europe/Madrid (UC-001 own history).</summary>
    Task<IReadOnlyList<ClockingRecord>> FindByAccountMonthAsync(string account, int year, int month, CancellationToken cancellationToken = default);

    /// <summary>Every employee's clockings of a calendar month — the export and oversight window (UC-009, UC-010).</summary>
    Task<IReadOnlyList<ClockingRecord>> FindByMadridMonthAsync(int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Append one row. Raises DuplicateIdempotencyKeyException when the key already exists
    /// (ux_clocking_idempotency_key) and ClockingRuleViolationException when the calendar day
    /// already carries an effective row of that kind (ux_clocking_root).
    /// </summary>
    Task<long> InsertAsync(ClockingRecord record, CancellationToken cancellationToken = default);
}

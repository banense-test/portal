using Portal.Domain.Clocking;

namespace Portal.Api.Clocking;

/// <summary>
/// INT-001 Clocking — offered by COMP-002 Clocking Service.
/// The ordinary press is one insert with no audit write on its path (SS-03).
/// </summary>
public interface IClocking
{
    /// <summary>The effective clock-in and clock-out of the Madrid calendar date of now.</summary>
    Task<ClockingStatus> TodayStatusAsync(string account, CancellationToken cancellationToken = default);

    /// <summary>
    /// Record a press from the client timestamp and its idempotency key. A repeated key
    /// returns the row it produced with WasDuplicate = true and writes nothing (AC-005).
    /// </summary>
    Task<RecordedClocking> RecordPressAsync(
        string account, ClockingKind kind, DateTimeOffset pressedAtUtc, Guid idempotencyKey,
        CancellationToken cancellationToken = default);

    /// <summary>The caller's own clockings of one calendar month (UC-001 history).</summary>
    Task<IReadOnlyList<ClockingRecord>> CurrentMonthHistoryAsync(
        string account, int year, int month, CancellationToken cancellationToken = default);
}

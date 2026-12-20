using Portal.Domain.Clocking;
using Portal.Infrastructure.Persistence;

namespace Portal.Api.Clocking;

/// <summary>
/// CLS-012 ClockingService — implements INT-001 for COMP-002 Clocking Service.
/// Accepts the client timestamp as pressedAtUtc (AC-005), resolves the calendar date in
/// Europe/Madrid and stores it (SS-04), and de-duplicates on the idempotency key: a
/// repeated key returns the stored row and writes nothing (R008). No audit row is written
/// on this path (SS-03) and no external call is made — the press is one insert (NFR-001).
/// </summary>
public sealed class ClockingService : IClocking
{
    private readonly IClockingRepository _store;
    private readonly TimeProvider _time;

    public ClockingService(IClockingRepository store, TimeProvider? timeProvider = null)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _time = timeProvider ?? TimeProvider.System;
    }

    public async Task<ClockingStatus> TodayStatusAsync(string account, CancellationToken cancellationToken = default)
    {
        RequireAccount(account);
        account = account.Trim();

        var today = ClockingDay.ResolveCalendarDate(_time.GetUtcNow());
        var clockIn = await _store.FindEffectiveAsync(account, today, ClockingKind.ClockIn, cancellationToken).ConfigureAwait(false);
        var clockOut = await _store.FindEffectiveAsync(account, today, ClockingKind.ClockOut, cancellationToken).ConfigureAwait(false);

        return new ClockingStatus
        {
            CalendarDate = today,
            ClockInAtUtc = clockIn?.PressedAtUtc,
            ClockOutAtUtc = clockOut?.PressedAtUtc,
            IsComplete = clockIn is not null && clockOut is not null
        };
    }

    public async Task<RecordedClocking> RecordPressAsync(
        string account, ClockingKind kind, DateTimeOffset pressedAtUtc, Guid idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        RequireAccount(account);
        account = account.Trim();

        if (idempotencyKey == Guid.Empty)
        {
            throw new ArgumentException("AC-005: every press carries a non-empty idempotency key.", nameof(idempotencyKey));
        }

        // AC-005: a retry carries the key the first press generated — answer with the stored row.
        var storedForThisKey = await _store.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken).ConfigureAwait(false);
        if (storedForThisKey is not null)
        {
            return Duplicate(storedForThisKey);
        }

        var calendarDate = ClockingDay.ResolveCalendarDate(pressedAtUtc);
        var effectiveClockIn = await _store
            .FindEffectiveAsync(account, calendarDate, ClockingKind.ClockIn, cancellationToken)
            .ConfigureAwait(false);

        if (kind == ClockingKind.ClockOut && effectiveClockIn is null)
        {
            throw new ClockingRuleViolationException(
                "CON-001: a Clock Out needs an effective Clock In on the same calendar date.");
        }

        if (kind == ClockingKind.ClockIn && effectiveClockIn is not null)
        {
            throw new ClockingRuleViolationException(
                "CON-001: the calendar day already carries an effective Clock In.");
        }

        var record = new ClockingRecord
        {
            EmployeeAccount = account,
            CalendarDate = calendarDate,
            Kind = kind,
            PressedAtUtc = pressedAtUtc.ToUniversalTime(),
            IdempotencyKey = idempotencyKey,
            IsCorrection = false,
            SupersedesClockingId = null
        };

        try
        {
            var id = await _store.InsertAsync(record, cancellationToken).ConfigureAwait(false);

            return new RecordedClocking
            {
                Id = id,
                PressedAtUtc = record.PressedAtUtc,
                CalendarDate = calendarDate,
                WasDuplicate = false
            };
        }
        catch (DuplicateIdempotencyKeyException)
        {
            // R008: a concurrent copy of the same press won the insert — return its row.
            var winner = await _store.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException(
                    "AC-005: the store reported a duplicate idempotency key but holds no row for it.");

            return Duplicate(winner);
        }
    }

    public Task<IReadOnlyList<ClockingRecord>> CurrentMonthHistoryAsync(
        string account, int year, int month, CancellationToken cancellationToken = default)
    {
        RequireAccount(account);

        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), month, "A calendar month is 1..12.");
        }

        return _store.FindByAccountMonthAsync(account.Trim(), year, month, cancellationToken);
    }

    private static RecordedClocking Duplicate(ClockingRecord stored) => new()
    {
        Id = stored.Id,
        PressedAtUtc = stored.PressedAtUtc,
        CalendarDate = stored.CalendarDate,
        WasDuplicate = true
    };

    private static void RequireAccount(string account)
    {
        if (string.IsNullOrWhiteSpace(account))
        {
            throw new ArgumentException("The caller account (sAMAccountName) is required.", nameof(account));
        }
    }
}

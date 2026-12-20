namespace Portal.Domain.Clocking;

/// <summary>
/// CLS-013 ClockingRecord — one row of the append-only clocking chain (TBL-001).
/// The row is never updated and never deleted (CON-002): a correction appends a new row
/// that supersedes the effective one (SS-12). CalendarDate is the Europe/Madrid date
/// resolved at accept time and stored — the day is a stored fact (SS-04, CON-008).
/// </summary>
public sealed class ClockingRecord
{
    public long Id { get; set; }

    /// <summary>The employee's sAMAccountName — the identity the session carries (CON-009).</summary>
    public string EmployeeAccount { get; set; } = string.Empty;

    /// <summary>The Europe/Madrid calendar date this clocking belongs to (SS-04).</summary>
    public DateOnly CalendarDate { get; set; }

    public ClockingKind Kind { get; set; }

    /// <summary>The time the employee pressed the button, in UTC — never the receipt time (AC-005, CON-008).</summary>
    public DateTimeOffset PressedAtUtc { get; set; }

    /// <summary>The key generated at the press (AC-005); null on an HR correction.</summary>
    public Guid? IdempotencyKey { get; set; }

    /// <summary>True when HR corrected or inserted this row (CON-002, SS-12).</summary>
    public bool IsCorrection { get; set; }

    /// <summary>The effective row this row supersedes; null for an ordinary press or an insertion.</summary>
    public long? SupersedesClockingId { get; set; }
}

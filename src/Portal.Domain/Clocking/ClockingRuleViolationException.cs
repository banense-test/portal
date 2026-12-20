namespace Portal.Domain.Clocking;

/// <summary>
/// A clocking write was refused by a declared rule — CON-001 (one pair per employee per
/// calendar day, no pair across midnight) or CON-002 (an HR-only correction needs a reason).
/// Nothing was stored when this is raised.
/// </summary>
public sealed class ClockingRuleViolationException : Exception
{
    public ClockingRuleViolationException(string message) : base(message)
    {
    }
}

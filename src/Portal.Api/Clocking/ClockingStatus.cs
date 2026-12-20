namespace Portal.Api.Clocking;

/// <summary>What the clocking page renders: the one button matching the employee's status (FR-001, CON-001).</summary>
public sealed record ClockingStatus
{
    public DateOnly CalendarDate { get; init; }

    public DateTimeOffset? ClockInAtUtc { get; init; }

    public DateTimeOffset? ClockOutAtUtc { get; init; }

    public bool IsComplete { get; init; }
}

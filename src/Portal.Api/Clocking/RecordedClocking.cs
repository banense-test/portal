namespace Portal.Api.Clocking;

/// <summary>
/// The answer to a press. WasDuplicate = true means the key had already produced a row:
/// the call wrote nothing and returns the stored time (AC-005, R008).
/// </summary>
public sealed record RecordedClocking
{
    public long Id { get; init; }

    public DateTimeOffset PressedAtUtc { get; init; }

    public DateOnly CalendarDate { get; init; }

    public bool WasDuplicate { get; init; }
}

namespace Portal.Domain.Clocking;

/// <summary>CON-001: a clocking is a clock-in or a clock-out, and nothing else.</summary>
public enum ClockingKind
{
    ClockIn,
    ClockOut
}

/// <summary>The stored text of the clocking kind, matching ck_clocking_kind in the baseline schema.</summary>
public static class ClockingKindList
{
    public static string ToStoredValue(ClockingKind kind) => kind switch
    {
        ClockingKind.ClockIn => "ClockIn",
        ClockingKind.ClockOut => "ClockOut",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "ck_clocking_kind: unknown clocking kind.")
    };

    public static bool TryParse(string? value, out ClockingKind kind)
    {
        switch (value)
        {
            case "ClockIn": kind = ClockingKind.ClockIn; return true;
            case "ClockOut": kind = ClockingKind.ClockOut; return true;
            default: kind = default; return false;
        }
    }
}

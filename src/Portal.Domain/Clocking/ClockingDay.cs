namespace Portal.Domain.Clocking;

/// <summary>
/// SS-04, CON-008: the calendar day is resolved in Europe/Madrid at accept time and stored.
/// All three offices are in this one timezone; nothing is normalised per user.
/// </summary>
public static class ClockingDay
{
    private static readonly TimeZoneInfo MadridTimeZone = ResolveMadrid();

    private static TimeZoneInfo ResolveMadrid()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time");
        }
    }

    /// <summary>The Europe/Madrid calendar date of an instant — stored as calendar_date (SS-04).</summary>
    public static DateOnly ResolveCalendarDate(DateTimeOffset instantUtc)
        => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instantUtc, MadridTimeZone).DateTime);

    /// <summary>The Europe/Madrid local time of an instant — the time shown on screen (CON-008).</summary>
    public static DateTimeOffset ToMadrid(DateTimeOffset instantUtc)
        => TimeZoneInfo.ConvertTime(instantUtc, MadridTimeZone);

    /// <summary>The first and the last calendar date of one month — the export month window (FR-009).</summary>
    public static (DateOnly First, DateOnly Last) MonthWindow(int year, int month)
    {
        var first = new DateOnly(year, month, 1);
        return (first, first.AddMonths(1).AddDays(-1));
    }

    /// <summary>
    /// UC-009 A8, UC-010 A6: a year 1..9999 with a month 1..12 is a calendar month. A month
    /// reference that fails this check is refused inline by the screen that received it —
    /// nothing is read and no file is produced.
    /// </summary>
    public static bool IsCalendarMonth(int year, int month)
        => year is >= 1 and <= 9999 && month is >= 1 and <= 12;
}

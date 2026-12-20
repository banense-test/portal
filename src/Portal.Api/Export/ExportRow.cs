using System.Globalization;

namespace Portal.Api.Export;

/// <summary>
/// CLS-016 ExportRow — one exported line of COMP-004, built per row and discarded.
/// FR-009: the eight columns in the declared order. ClockOut and HoursWorked stay null
/// (empty in the CSV) where no clock-out exists — a zero would state the employee worked
/// no hours. ToCsvLine formats with InvariantCulture.
/// </summary>
public sealed record ExportRow
{
    /// <summary>The eight declared columns, in the declared order (FR-009).</summary>
    public const string Header = "EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected";

    /// <summary>CON-009: the AD sAMAccountName, written as-is.</summary>
    public string EmployeeId { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    /// <summary>The declared worker-category text, or null (empty in the CSV) when no link exists (CON-005).</summary>
    public string? WorkerCategory { get; init; }

    /// <summary>Written ISO 8601 (2026-06-22, FR-009).</summary>
    public DateOnly Date { get; init; }

    /// <summary>Europe/Madrid local time, rendered HH:mm without seconds (FR-009).</summary>
    public TimeOnly? ClockIn { get; init; }

    /// <summary>Europe/Madrid local time, rendered HH:mm; empty when the clock-out is missing.</summary>
    public TimeOnly? ClockOut { get; init; }

    /// <summary>Decimal hours, two decimals, from the recorded times; empty when the clock-out is missing.</summary>
    public decimal? HoursWorked { get; init; }

    /// <summary>Y when HR corrected or inserted any clocking of that day, N otherwise (FR-009).</summary>
    public bool Corrected { get; init; }

    public string ToCsvLine()
    {
        var fields = new[]
        {
            Escape(EmployeeId),
            Escape(FullName),
            Escape(WorkerCategory),
            Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ClockIn is { } clockIn ? clockIn.ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty,
            ClockOut is { } clockOut ? clockOut.ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty,
            HoursWorked is { } hours ? hours.ToString("0.00", CultureInfo.InvariantCulture) : string.Empty,
            Corrected ? "Y" : "N"
        };

        return string.Join(",", fields);
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

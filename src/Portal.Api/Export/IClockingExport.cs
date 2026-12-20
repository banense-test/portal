namespace Portal.Api.Export;

/// <summary>
/// INT-003 IClockingExport — offered by COMP-004 Clocking Report Export.
/// The monthly export contract of FR-009 (SS-07, ADR-008).
/// </summary>
public interface IClockingExport
{
    /// <summary>
    /// The CSV of one calendar month in Europe/Madrid: header EmployeeId, FullName,
    /// WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected; one row per employee
    /// per day with at least one clocking; empty ClockOut and HoursWorked where no clock-out
    /// exists; no store write; when AD is unreachable the call fails and no partial file is
    /// produced.
    /// </summary>
    Task<ExportResult> ExportMonthAsync(int year, int month, CancellationToken cancellationToken = default);
}

using System.Globalization;
using System.Text;
using Portal.Api.Category;
using Portal.Domain.Clocking;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Infrastructure.Persistence;

namespace Portal.Api.Export;

/// <summary>
/// CLS-015 ClockingReportExporter — implements INT-003 for COMP-004 Clocking Report Export.
/// Reads the Madrid-month window from the clocking record family (IClockingRepository,
/// INT-010), joins the worker category by AD user id (INT-006) and the name from AD
/// (INT-009). FR-009: one row per employee per day with at least one clocking; the
/// effective rows of the append-only chain; Corrected = Y when any row of the day is a
/// correction; empty (never zero) where the clock-out is missing.
/// </summary>
public sealed class ClockingReportExporter : IClockingExport
{
    private const string LineEnding = "\r\n";

    private readonly IClockingRepository _clockings;
    private readonly ICategoryRegistry _categories;
    private readonly IADDirectoryRead _directory;

    public ClockingReportExporter(
        IClockingRepository clockings, ICategoryRegistry categories, IADDirectoryRead directory)
    {
        _clockings = clockings ?? throw new ArgumentNullException(nameof(clockings));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _directory = directory ?? throw new ArgumentNullException(nameof(directory));
    }

    public async Task<ExportResult> ExportMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), month, "A calendar month is 1..12.");
        }

        var clockings = await _clockings.FindByMadridMonthAsync(year, month, cancellationToken).ConfigureAwait(false);

        var days = new List<EmployeeDay>();
        foreach (var group in clockings.GroupBy(c => (c.EmployeeAccount, c.CalendarDate)))
        {
            var rows = group.ToList();
            var superseded = rows
                .Where(r => r.SupersedesClockingId is not null)
                .Select(r => r.SupersedesClockingId!.Value)
                .ToHashSet();

            days.Add(new EmployeeDay(
                group.Key.EmployeeAccount,
                group.Key.CalendarDate,
                Effective(rows, ClockingKind.ClockIn, superseded),
                Effective(rows, ClockingKind.ClockOut, superseded),
                rows.Any(r => r.IsCorrection)));
        }

        var accounts = days.Select(d => d.Account).ToHashSet(StringComparer.Ordinal);

        // INT-009 first: when AD is unreachable the call fails and no partial file is produced.
        var names = await ResolveNamesAsync(accounts, cancellationToken).ConfigureAwait(false);
        var categories = accounts.Count == 0
            ? new Dictionary<string, WorkerCategory>(StringComparer.Ordinal)
            : await _categories.ReadAsync(accounts, cancellationToken).ConfigureAwait(false);

        var csv = new StringBuilder();
        csv.Append(ExportRow.Header).Append(LineEnding);

        var rowCount = 0;
        foreach (var day in days.OrderBy(d => d.Date).ThenBy(d => d.Account, StringComparer.Ordinal))
        {
            // FR-009: hours from the recorded times, never from the minute-rounded values shown.
            var hours = day.ClockIn is not null && day.ClockOut is not null
                ? Round((day.ClockOut.PressedAtUtc - day.ClockIn.PressedAtUtc).TotalHours)
                : (decimal?)null;

            var row = new ExportRow
            {
                EmployeeId = day.Account,
                FullName = names.TryGetValue(day.Account, out var name) ? name : day.Account,
                WorkerCategory = categories.TryGetValue(day.Account, out var category)
                    ? WorkerCategoryList.ToStoredValue(category)
                    : null,
                Date = day.Date,
                ClockIn = day.ClockIn is null ? null : LocalTime(day.ClockIn.PressedAtUtc),
                ClockOut = day.ClockOut is null ? null : LocalTime(day.ClockOut.PressedAtUtc),
                HoursWorked = hours,
                Corrected = day.Corrected
            };

            csv.Append(row.ToCsvLine()).Append(LineEnding);
            rowCount++;
        }

        return new ExportResult
        {
            FileName = $"clocking-{year:D4}-{month:D2}.csv",
            RowCount = rowCount,
            Csv = new MemoryStream(Encoding.UTF8.GetBytes(csv.ToString()))
        };
    }

    private async Task<IReadOnlyDictionary<string, string>> ResolveNamesAsync(
        IReadOnlySet<string> accounts, CancellationToken cancellationToken)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        if (accounts.Count == 0)
        {
            return names;
        }

        var records = await _directory
            .ReadEmployeesAsync(new AdSearchQuery { Accounts = accounts.ToList() }, cancellationToken)
            .ConfigureAwait(false);

        foreach (var record in records)
        {
            if (!string.IsNullOrWhiteSpace(record.DisplayName))
            {
                names[record.AdUserId] = record.DisplayName;
            }
        }

        return names;
    }

    private static ClockingRecord? Effective(
        IReadOnlyList<ClockingRecord> rows, ClockingKind kind, IReadOnlySet<long> superseded)
        => rows
            .Where(r => r.Kind == kind && !superseded.Contains(r.Id))
            .OrderByDescending(r => r.Id)
            .FirstOrDefault();

    private static TimeOnly LocalTime(DateTimeOffset instantUtc)
        => TimeOnly.FromDateTime(ClockingDay.ToMadrid(instantUtc).DateTime);

    private static decimal Round(double hours)
        => Math.Round((decimal)hours, 2, MidpointRounding.AwayFromZero);

    private sealed record EmployeeDay(
        string Account, DateOnly Date, ClockingRecord? ClockIn, ClockingRecord? ClockOut, bool Corrected);
}

namespace Portal.Api.Export;

/// <summary>What INT-003 ExportMonthAsync returns: the file name, its row count and the CSV.</summary>
public sealed record ExportResult
{
    public string FileName { get; init; } = string.Empty;

    public int RowCount { get; init; }

    public Stream Csv { get; init; } = Stream.Null;
}

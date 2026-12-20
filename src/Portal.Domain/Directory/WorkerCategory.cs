namespace Portal.Domain.Directory;

/// <summary>
/// CON-005: the closed list of exactly four worker categories, fixed for this project.
/// Not configurable; no administration surface; no fifth value without a Change Request.
/// </summary>
public enum WorkerCategory
{
    FullTime,
    PartTime,
    Contractor,
    Intern
}

/// <summary>
/// The stored and exported text of the worker-category closed list (CON-005).
/// The values are written to worker_category_link.category and to the CSV export
/// column exactly as listed here.
/// </summary>
public static class WorkerCategoryList
{
    public static IReadOnlyList<WorkerCategory> All { get; } = new[]
    {
        WorkerCategory.FullTime,
        WorkerCategory.PartTime,
        WorkerCategory.Contractor,
        WorkerCategory.Intern
    };

    public static string ToStoredValue(WorkerCategory category) => category switch
    {
        WorkerCategory.FullTime => "Full-time",
        WorkerCategory.PartTime => "Part-time",
        WorkerCategory.Contractor => "Contractor",
        WorkerCategory.Intern => "Intern",
        _ => throw new ArgumentOutOfRangeException(
            nameof(category), category, "CON-005: the value is outside the closed list of four.")
    };

    public static bool TryParse(string? value, out WorkerCategory category)
    {
        foreach (var candidate in All)
        {
            if (string.Equals(ToStoredValue(candidate), value, StringComparison.Ordinal))
            {
                category = candidate;
                return true;
            }
        }

        category = default;
        return false;
    }
}

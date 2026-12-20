using Xunit;

namespace Portal.Tests.Schema;

/// <summary>
/// The store invariants R008 and CON-001 rest on are constraints of the schema, not checks
/// in one handler (ADR-004). These tests hold the baseline migration to them; the constraints
/// themselves are fired against a PostgreSQL 18 instance in Portal.Tests.Integration.
/// </summary>
public class BaselineSchemaTests
{
    private static string ReadBaseline()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Portal.sln")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var path = Path.Combine(directory!.FullName, "deploy", "sql", "0001_baseline.sql");
        Assert.True(File.Exists(path), $"The baseline migration was not found at {path}.");
        return File.ReadAllText(path);
    }

    [Fact]
    public void Baseline_holds_the_unique_idempotency_key_on_clocking_record()
    {
        var sql = ReadBaseline();

        Assert.Contains("CREATE UNIQUE INDEX ux_clocking_idempotency_key", sql);
        Assert.Contains("ON clocking_record (idempotency_key) WHERE idempotency_key IS NOT NULL", sql);
    }

    [Fact]
    public void Baseline_holds_one_effective_row_per_employee_date_and_kind()
    {
        var sql = ReadBaseline();

        Assert.Contains("CREATE UNIQUE INDEX ux_clocking_root", sql);
        Assert.Contains("ON clocking_record (employee_account, calendar_date, kind)", sql);
        Assert.Contains("WHERE supersedes_clocking_id IS NULL", sql);
    }

    [Fact]
    public void Baseline_holds_single_supersession()
    {
        var sql = ReadBaseline();

        Assert.Contains("CREATE UNIQUE INDEX ux_clocking_supersedes", sql);
        Assert.Contains("ON clocking_record (supersedes_clocking_id) WHERE supersedes_clocking_id IS NOT NULL", sql);
    }

    [Fact]
    public void Baseline_gives_the_application_role_no_update_and_no_delete_on_clocking_record()
    {
        var sql = ReadBaseline();
        var grant = sql
            .Split('\n')
            .Single(line => line.StartsWith("GRANT", StringComparison.Ordinal)
                            && line.Contains("ON clocking_record", StringComparison.Ordinal));

        Assert.Contains("SELECT, INSERT", grant);
        Assert.DoesNotContain("UPDATE", grant);
        Assert.DoesNotContain("DELETE", grant);
    }

    [Fact]
    public void Baseline_creates_the_application_role_before_the_first_grant_that_names_it()
    {
        var lines = ReadBaseline().Split('\n');
        var create = Array.FindIndex(lines, line => line.Contains("CREATE ROLE portal_app", StringComparison.Ordinal));
        var firstGrant = Array.FindIndex(lines, line => line.StartsWith("GRANT", StringComparison.Ordinal));

        Assert.True(create >= 0, "The script grants to portal_app but never creates the role (Issue #4).");
        Assert.True(firstGrant >= 0);
        Assert.True(create < firstGrant, "The role must exist before the GRANTs are executed.");
        Assert.DoesNotContain("PASSWORD", ReadBaseline(), StringComparison.OrdinalIgnoreCase);
    }
}

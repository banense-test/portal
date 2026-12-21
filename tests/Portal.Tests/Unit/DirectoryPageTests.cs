using System.Security.Claims;
using Portal.Api.Category;
using Portal.Api.Directory;
using Portal.Api.Identity;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Tests.StandIns;
using Portal.Web.Pages;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// CLS-004 DirectoryView — the directory screen over INT-005. Retires R001's visible path:
/// an entry whose job title and extension are empty renders empty (the em dash), no default
/// is invented, and the category filter still applies. The SS-01 refusal renders the
/// session-expired state inline and reads nothing (refusal contract).
/// </summary>
public class DirectoryPageTests
{
    private static ClaimsPrincipal Employee() => new(new ClaimsIdentity(
        new[] { new Claim("sAMAccountName", "lgomez"), new Claim("name", "Laura Gomez") }, "oidc"));

    private static ClaimsPrincipal NoAccountClaim() => new(new ClaimsIdentity(
        new[] { new Claim("name", "Nobody") }, "oidc"));

    private static DirectoryModel CreateModel(StandInDirectory? directory = null, IDictionary<string, WorkerCategory>? links = null)
    {
        var search = new DirectorySearchService(
            directory ?? StandInDirectory.WithDeclaredFixture(),
            new WorkerCategoryService(new StandInCategoryRepository(links)));
        var authorisation = new PortalAuthorizer(new PortalIdentityOptions { AccountClaimType = "sAMAccountName" });
        return new DirectoryModel(search, authorisation);
    }

    [Fact]
    public async Task An_entry_with_empty_job_title_and_extension_renders_both_empty()
    {
        var page = CreateModel();

        await page.LoadAsync(Employee());

        var row = Assert.Single(page.Entries, r => r.Name.Display == "Miguel Torres");
        Assert.Equal("\u2014", row.JobTitle.Display);
        Assert.Equal("\u2014", row.Extension.Display);
        Assert.Equal("IT", row.Department.Display);
    }

    [Fact]
    public async Task The_category_column_renders_the_declared_text_or_the_em_dash()
    {
        var page = CreateModel(links: new Dictionary<string, WorkerCategory> { ["lgomez"] = WorkerCategory.FullTime });

        await page.LoadAsync(Employee());

        Assert.Equal("Full-time", page.Entries.Single(r => r.Name.Display == "Laura Gomez").Category.Display);
        Assert.Equal("\u2014", page.Entries.Single(r => r.Name.Display == "Miguel Torres").Category.Display);
    }

    [Fact]
    public async Task The_category_filter_keeps_only_the_matching_entries()
    {
        var page = CreateModel(links: new Dictionary<string, WorkerCategory>
        {
            ["lgomez"] = WorkerCategory.FullTime,
            ["jperez"] = WorkerCategory.Intern
        });
        page.Category = "Intern";

        await page.LoadAsync(Employee());

        var only = Assert.Single(page.Entries);
        Assert.Equal("Juan Perez", only.Name.Display);
    }

    [Fact]
    public async Task An_unknown_category_filter_value_is_ignored_rather_than_invented()
    {
        var page = CreateModel();
        page.Category = "Manager";

        await page.LoadAsync(Employee());

        Assert.Equal(3, page.Entries.Count);
    }

    [Fact]
    public async Task A_failed_directory_read_shows_no_connection_and_returns_no_entries()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        directory.Failure = new DirectoryReadUnavailableException("The Active Directory read failed.");
        var page = CreateModel(directory);

        await page.LoadAsync(Employee());

        Assert.True(page.NoConnection);
        Assert.Empty(page.Entries);
    }

    [Fact]
    public async Task The_search_criteria_reach_the_directory_read_trimmed()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        var page = CreateModel(directory);
        page.Name = "  laura ";
        page.Department = " IT ";

        await page.LoadAsync(Employee());

        Assert.Equal("laura", directory.LastQuery!.Name);
        Assert.Equal("IT", directory.LastQuery.Department);
    }

    [Fact]
    public async Task The_page_resolves_the_caller_through_the_authorisation_interface()
    {
        var page = CreateModel();

        await page.LoadAsync(Employee());

        Assert.Equal("lgomez", page.Caller!.SamAccountName);
    }

    // --- SS-01: the session-expired inline state (refusal contract) ---

    [Fact]
    public async Task A_session_with_no_account_claim_renders_the_session_expired_state_and_reads_nothing()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        var page = CreateModel(directory);

        await page.LoadAsync(NoAccountClaim());

        Assert.True(page.SessionExpired);
        Assert.Null(page.Caller);
        Assert.Empty(page.Entries);
        Assert.False(page.NoConnection);
        Assert.Equal(0, directory.ReadCount);
    }

    [Fact]
    public void The_category_options_are_the_four_declared_values_in_order()
    {
        Assert.Equal(
            new[] { "Full-time", "Part-time", "Contractor", "Intern" },
            DirectoryModel.CategoryOptions.Select(o => o.Text).ToArray());
    }

    [Fact]
    public void The_directory_markup_renders_the_seven_columns_of_the_colleague_row()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Portal.sln")))
        {
            directory = directory.Parent;
        }

        var markup = File.ReadAllText(Path.Combine(directory!.FullName, "src", "Portal.Web", "Pages", "Directory.cshtml"));

        foreach (var column in new[] { "Name", "Job title", "Department", "Office", "Email", "Extension", "Worker category" })
        {
            Assert.Contains(column, markup);
        }

        Assert.Contains("Model.SessionExpired", markup);
    }
}

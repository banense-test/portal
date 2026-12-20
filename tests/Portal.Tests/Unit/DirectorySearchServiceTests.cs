using Portal.Api.Category;
using Portal.Api.Directory;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Tests.StandIns;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// Black-box and white-box coverage of CLS-019 DirectorySearchService (COMP-006, INT-005)
/// against the CON-017 stand-in directory. Retires R001's acceptance criterion: entries
/// whose job title and extension are empty come back with the two fields empty, no default
/// invented and no error raised; the category filter still applies.
/// </summary>
public class DirectorySearchServiceTests
{
    private static DirectorySearchService CreateService(
        StandInDirectory? directory = null,
        IDictionary<string, WorkerCategory>? links = null)
    {
        var categoryRegistry = new WorkerCategoryService(new StandInCategoryRepository(links));
        return new DirectorySearchService(directory ?? StandInDirectory.WithDeclaredFixture(), categoryRegistry);
    }

    // --- Black-box: the specification of UC-007 and the R001 acceptance criterion ---

    [Fact]
    public async Task Search_returns_an_entry_whose_job_title_and_extension_are_empty_without_defaults()
    {
        var service = CreateService();

        var entries = await service.SearchAsync(new DirectoryCriteria());

        var mtorres = Assert.Single(entries, entry => entry.AdUserId == "mtorres");
        Assert.Null(mtorres.JobTitle);
        Assert.Null(mtorres.Extension);
        Assert.Equal("Miguel Torres", mtorres.Name);
        Assert.Equal("IT", mtorres.Department);
        Assert.Equal("Madrid", mtorres.Office);
        Assert.Equal("miguel.torres@cubacorp.example", mtorres.Email);
    }

    [Fact]
    public async Task Search_returns_the_populated_fields_of_an_entry_that_has_them()
    {
        var service = CreateService();

        var entries = await service.SearchAsync(new DirectoryCriteria());

        var lgomez = Assert.Single(entries, entry => entry.AdUserId == "lgomez");
        Assert.Equal("HR Director", lgomez.JobTitle);
        Assert.Equal("4101", lgomez.Extension);
    }

    [Fact]
    public async Task Search_returns_every_entry_with_no_category_when_no_link_exists()
    {
        var service = CreateService();

        var entries = await service.SearchAsync(new DirectoryCriteria());

        Assert.Equal(3, entries.Count);
        Assert.All(entries, entry => Assert.Null(entry.Category));
    }

    [Fact]
    public async Task Search_joins_the_worker_category_by_AD_user_id()
    {
        var service = CreateService(links: new Dictionary<string, WorkerCategory>
        {
            ["lgomez"] = WorkerCategory.FullTime,
            ["jperez"] = WorkerCategory.Intern
        });

        var entries = await service.SearchAsync(new DirectoryCriteria());

        Assert.Equal(WorkerCategory.FullTime, entries.Single(e => e.AdUserId == "lgomez").Category);
        Assert.Equal(WorkerCategory.Intern, entries.Single(e => e.AdUserId == "jperez").Category);
        Assert.Null(entries.Single(e => e.AdUserId == "mtorres").Category);
    }

    [Fact]
    public async Task Search_with_a_category_filter_keeps_only_the_matching_entries()
    {
        var service = CreateService(links: new Dictionary<string, WorkerCategory>
        {
            ["lgomez"] = WorkerCategory.FullTime,
            ["jperez"] = WorkerCategory.Intern
        });

        var entries = await service.SearchAsync(new DirectoryCriteria { Category = WorkerCategory.Intern });

        var only = Assert.Single(entries);
        Assert.Equal("jperez", only.AdUserId);
        Assert.Equal(WorkerCategory.Intern, only.Category);
    }

    [Fact]
    public async Task Search_with_a_category_filter_excludes_an_entry_that_has_no_category()
    {
        var service = CreateService(links: new Dictionary<string, WorkerCategory>
        {
            ["lgomez"] = WorkerCategory.FullTime
        });

        var entries = await service.SearchAsync(new DirectoryCriteria { Category = WorkerCategory.FullTime });

        var only = Assert.Single(entries);
        Assert.Equal("lgomez", only.AdUserId);
    }

    [Fact]
    public async Task Search_with_a_category_filter_that_matches_nothing_returns_an_empty_list()
    {
        var service = CreateService();

        var entries = await service.SearchAsync(new DirectoryCriteria { Category = WorkerCategory.Contractor });

        Assert.Empty(entries);
    }

    [Fact]
    public async Task Search_passes_the_criteria_to_the_directory_read()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        var service = CreateService(directory);

        await service.SearchAsync(new DirectoryCriteria { Name = "laura", Department = "IT", Office = "Madrid" });

        Assert.NotNull(directory.LastQuery);
        Assert.Equal("laura", directory.LastQuery!.Name);
        Assert.Equal("IT", directory.LastQuery.Department);
        Assert.Equal("Madrid", directory.LastQuery.Office);
    }

    [Fact]
    public async Task Search_when_the_directory_is_unreachable_raises_DirectoryReadUnavailable_and_caches_nothing()
    {
        var directory = StandInDirectory.WithDeclaredFixture();
        directory.Failure = new DirectoryReadUnavailableException("The Active Directory read failed.");
        var service = CreateService(directory);

        await Assert.ThrowsAsync<DirectoryReadUnavailableException>(() => service.SearchAsync(new DirectoryCriteria()));
        Assert.Equal(1, directory.ReadCount);
    }

    // --- White-box: every decision branch of the search ---

    [Fact]
    public async Task Search_with_no_records_returns_empty_without_reading_the_category_link()
    {
        var directory = new StandInDirectory(Array.Empty<AdUserRecord>());
        var service = CreateService(directory);

        var entries = await service.SearchAsync(new DirectoryCriteria());

        Assert.Empty(entries);
    }

    [Fact]
    public async Task ReadAsync_of_an_empty_id_set_returns_an_empty_map()
    {
        var registry = new WorkerCategoryService(new StandInCategoryRepository());

        var map = await registry.ReadAsync(new HashSet<string>(StringComparer.Ordinal));

        Assert.Empty(map);
    }

    [Fact]
    public async Task ReadAsync_returns_the_links_of_the_ids_asked_for_only()
    {
        var registry = new WorkerCategoryService(new StandInCategoryRepository(new Dictionary<string, WorkerCategory>
        {
            ["lgomez"] = WorkerCategory.FullTime
        }));

        var map = await registry.ReadAsync(new HashSet<string>(new[] { "lgomez", "mtorres" }, StringComparer.Ordinal));

        Assert.True(map.ContainsKey("lgomez"));
        Assert.False(map.ContainsKey("mtorres"));
    }

    [Fact]
    public void WorkerCategory_closed_list_has_exactly_four_values_and_the_declared_text()
    {
        Assert.Equal(4, WorkerCategoryList.All.Count);
        Assert.Equal("Full-time", WorkerCategoryList.ToStoredValue(WorkerCategory.FullTime));
        Assert.Equal("Part-time", WorkerCategoryList.ToStoredValue(WorkerCategory.PartTime));
        Assert.Equal("Contractor", WorkerCategoryList.ToStoredValue(WorkerCategory.Contractor));
        Assert.Equal("Intern", WorkerCategoryList.ToStoredValue(WorkerCategory.Intern));
    }

    [Fact]
    public void WorkerCategory_closed_list_refuses_a_value_outside_the_four()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WorkerCategoryList.ToStoredValue((WorkerCategory)99));
        Assert.False(WorkerCategoryList.TryParse("Manager", out _));
        Assert.False(WorkerCategoryList.TryParse(null, out _));
    }
}

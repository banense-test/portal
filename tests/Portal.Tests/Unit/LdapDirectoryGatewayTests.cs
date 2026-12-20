using Portal.Infrastructure.AdDirectory;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// White-box coverage of CLS-026 LdapDirectoryGateway: the LDAP filter that carries the
/// criteria, the escaping of an assertion value, and the attribute mapping where an
/// absent attribute stays null (R001).
/// </summary>
public class LdapDirectoryGatewayTests
{
    [Fact]
    public void BuildFilter_with_no_criteria_returns_the_person_scope_filter()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery());

        Assert.Equal("(&(objectCategory=person)(objectClass=user))", filter);
    }

    [Fact]
    public void BuildFilter_with_name_pushes_the_wildcard_clauses_into_the_filter()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery { Name = "laura" });

        Assert.Equal("(&(objectCategory=person)(objectClass=user)(|(displayName=*laura*)(cn=*laura*)(sAMAccountName=*laura*)))", filter);
    }

    [Fact]
    public void BuildFilter_with_department_and_office_pushes_both_into_the_filter()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery { Department = "IT", Office = "Madrid" });

        Assert.Equal("(&(objectCategory=person)(objectClass=user)(department=IT)(physicalDeliveryOfficeName=Madrid))", filter);
    }

    [Fact]
    public void BuildFilter_with_a_single_account_emits_one_equality_clause()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery { Accounts = new[] { "lgomez" } });

        Assert.Equal("(&(objectCategory=person)(objectClass=user)(sAMAccountName=lgomez))", filter);
    }

    [Fact]
    public void BuildFilter_with_several_accounts_emits_one_or_alternation()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery { Accounts = new[] { "lgomez", "mtorres" } });

        Assert.Equal("(&(objectCategory=person)(objectClass=user)(|(sAMAccountName=lgomez)(sAMAccountName=mtorres)))", filter);
    }

    [Fact]
    public void BuildFilter_with_blank_criteria_emits_no_clause_for_them()
    {
        var filter = LdapDirectoryGateway.BuildFilter(new AdSearchQuery { Name = "   ", Department = "", Office = null });

        Assert.Equal("(&(objectCategory=person)(objectClass=user))", filter);
    }

    [Theory]
    [InlineData("a(b)c", "a\\28b\\29c")]
    [InlineData("a*b", "a\\2ab")]
    [InlineData("a\\b", "a\\5cb")]
    public void EscapeAssertionValue_escapes_the_RFC4515_special_characters(string input, string expected)
    {
        Assert.Equal(expected, LdapDirectoryGateway.EscapeAssertionValue(input));
    }

    [Fact]
    public void MapUser_keeps_absent_job_title_and_extension_null_and_invents_no_default()
    {
        var record = LdapDirectoryGateway.MapUser(
            "mtorres", "Miguel Torres", jobTitle: null, department: "IT", office: "Madrid",
            email: "miguel.torres@cubacorp.example", extension: null);

        Assert.Equal("mtorres", record.AdUserId);
        Assert.Equal("mtorres", record.SamAccountName);
        Assert.Null(record.JobTitle);
        Assert.Null(record.Extension);
        Assert.Equal("IT", record.Department);
    }

    [Fact]
    public void MapUser_treats_a_blank_attribute_as_absent()
    {
        var record = LdapDirectoryGateway.MapUser(
            "mtorres", "Miguel Torres", jobTitle: "   ", department: null, office: null,
            email: null, extension: "");

        Assert.Null(record.JobTitle);
        Assert.Null(record.Extension);
        Assert.Null(record.Department);
    }

    [Fact]
    public void MapUser_falls_back_to_the_account_when_no_display_name_is_set()
    {
        var record = LdapDirectoryGateway.MapUser("jperez", displayName: null, null, null, null, null, null);

        Assert.Equal("jperez", record.DisplayName);
    }

    [Fact]
    public void MapUser_keeps_a_populated_job_title_and_extension()
    {
        var record = LdapDirectoryGateway.MapUser(
            "lgomez", "Laura Gomez", "HR Director", "Human Resources", "Madrid",
            "laura.gomez@cubacorp.example", "4101");

        Assert.Equal("HR Director", record.JobTitle);
        Assert.Equal("4101", record.Extension);
    }
}

using System.Net;
using System.Net.Sockets;
using Portal.Api.Category;
using Portal.Api.Directory;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;
using Portal.Tests.StandIns;
using Xunit;

namespace Portal.Tests.Integration;

/// <summary>
/// R001 observed over the wire: CLS-026 LdapDirectoryGateway binds to the CON-017 stand-in
/// directory over TCP and reads the six AD-owned attributes back. An entry whose job title
/// and extension are empty comes back with the two fields null — no default invented and no
/// error raised — and the category join still applies (TC-014, TC-015, TC-019).
/// </summary>
public class LdapDirectoryGatewayWireTests
{
    private const string BaseDn = "dc=cubacorp,dc=example";

    private static StandInLdapServer StartDirectory() => new(new[]
    {
        StandInLdapEntry.User("lgomez",
            ("sAMAccountName", "lgomez"), ("displayName", "Laura Gomez"), ("title", "HR Director"),
            ("department", "Human Resources"), ("physicalDeliveryOfficeName", "Madrid"),
            ("mail", "laura.gomez@cubacorp.example"), ("telephoneNumber", "4101"),
            ("memberOf", "CN=Portal-HR,OU=Groups,DC=cubacorp,DC=example")),
        StandInLdapEntry.User("mtorres",
            ("sAMAccountName", "mtorres"), ("displayName", "Miguel Torres"), ("title", null),
            ("department", "IT"), ("physicalDeliveryOfficeName", "Madrid"),
            ("mail", "miguel.torres@cubacorp.example"), ("telephoneNumber", null)),
        StandInLdapEntry.User("jperez",
            ("sAMAccountName", "jperez"), ("displayName", "Juan Perez"), ("title", "Engineer"),
            ("department", "IT"), ("physicalDeliveryOfficeName", "Havana"),
            ("mail", "juan.perez@cubacorp.example"), ("telephoneNumber", null))
    });

    private static LdapDirectoryGateway Gateway(StandInLdapServer server) => new(new LdapDirectoryOptions
    {
        Host = server.Host,
        Port = server.Port,
        BindAccount = "cn=portal,dc=cubacorp,dc=example",
        BindPassword = "placeholder-bind-secret",
        BaseDn = BaseDn,
        UseTls = false
    });

    [Fact]
    public async Task ReadEmployeesAsync_binds_over_tcp_and_returns_the_populated_and_the_empty_attribute_entry()
    {
        using var server = StartDirectory();
        var gateway = Gateway(server);

        var records = await gateway.ReadEmployeesAsync(new AdSearchQuery());

        Assert.Equal(3, records.Count);

        var lgomez = Assert.Single(records, record => record.AdUserId == "lgomez");
        Assert.Equal("Laura Gomez", lgomez.DisplayName);
        Assert.Equal("HR Director", lgomez.JobTitle);
        Assert.Equal("4101", lgomez.Extension);

        var mtorres = Assert.Single(records, record => record.AdUserId == "mtorres");
        Assert.Null(mtorres.JobTitle);
        Assert.Null(mtorres.Extension);
        Assert.Equal("IT", mtorres.Department);
        Assert.Equal("miguel.torres@cubacorp.example", mtorres.Email);

        Assert.True(server.BindCount >= 1);
        Assert.Equal("cn=portal,dc=cubacorp,dc=example", server.LastBindAccount);
        Assert.True(server.SearchCount >= 1);
        Assert.Equal(BaseDn, server.LastBaseDn);
    }

    [Fact]
    public async Task ReadEmployeesAsync_sends_the_name_criterion_in_the_LDAP_filter_over_the_wire()
    {
        using var server = StartDirectory();
        var gateway = Gateway(server);

        await gateway.ReadEmployeesAsync(new AdSearchQuery { Name = "laura" });

        Assert.Equal(
            "(&(objectCategory=person)(objectClass=user)(|(displayName=*laura*)(cn=*laura*)(sAMAccountName=*laura*)))",
            server.LastFilter);
    }

    [Fact]
    public async Task ReadEmployeesAsync_sends_the_department_and_office_criteria_in_the_LDAP_filter_over_the_wire()
    {
        using var server = StartDirectory();
        var gateway = Gateway(server);

        await gateway.ReadEmployeesAsync(new AdSearchQuery { Department = "IT", Office = "Madrid" });

        Assert.Equal(
            "(&(objectCategory=person)(objectClass=user)(department=IT)(physicalDeliveryOfficeName=Madrid))",
            server.LastFilter);
    }

    [Fact]
    public async Task ReadGroupMembershipAsync_reads_memberOf_over_the_wire()
    {
        using var server = StartDirectory();
        var gateway = Gateway(server);

        var groups = await gateway.ReadGroupMembershipAsync("lgomez");

        Assert.Contains("CN=Portal-HR,OU=Groups,DC=cubacorp,DC=example", groups);
        Assert.Equal("(&(objectCategory=person)(objectClass=user)(sAMAccountName=lgomez))", server.LastFilter);
        Assert.Contains("memberOf", server.LastAttributes);
    }

    [Fact]
    public async Task DirectorySearch_over_the_gateway_joins_the_category_and_keeps_the_empty_attributes_empty()
    {
        using var server = StartDirectory();
        var search = new DirectorySearchService(
            Gateway(server),
            new WorkerCategoryService(new StandInCategoryRepository(new Dictionary<string, WorkerCategory>
            {
                ["lgomez"] = WorkerCategory.FullTime
            })));

        var filtered = await search.SearchAsync(new DirectoryCriteria { Category = WorkerCategory.FullTime });

        var only = Assert.Single(filtered);
        Assert.Equal("lgomez", only.AdUserId);
        Assert.Equal(WorkerCategory.FullTime, only.Category);

        var everyone = await search.SearchAsync(new DirectoryCriteria());
        var mtorres = Assert.Single(everyone, entry => entry.AdUserId == "mtorres");
        Assert.Null(mtorres.JobTitle);
        Assert.Null(mtorres.Extension);
        Assert.Equal("IT", mtorres.Department);
    }

    [Fact]
    public async Task ReadEmployeesAsync_when_the_directory_is_unreachable_raises_DirectoryReadUnavailableException()
    {
        var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var port = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();

        var gateway = new LdapDirectoryGateway(new LdapDirectoryOptions
        {
            Host = "127.0.0.1",
            Port = port,
            BindAccount = "cn=portal,dc=cubacorp,dc=example",
            BindPassword = "placeholder-bind-secret",
            BaseDn = BaseDn,
            UseTls = false
        });

        await Assert.ThrowsAsync<DirectoryReadUnavailableException>(() => gateway.ReadEmployeesAsync(new AdSearchQuery()));
    }
}

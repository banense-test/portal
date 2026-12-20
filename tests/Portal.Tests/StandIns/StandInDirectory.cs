using Portal.Infrastructure.AdDirectory;

namespace Portal.Tests.StandIns;

/// <summary>
/// CON-017 stand-in directory: the team controls it and it carries the declared attributes,
/// including entries whose job title or extension is empty (R001).
/// </summary>
public sealed class StandInDirectory : IADDirectoryRead
{
    private readonly IReadOnlyList<AdUserRecord> _records;

    public StandInDirectory(IReadOnlyList<AdUserRecord> records)
    {
        _records = records;
    }

    public AdSearchQuery? LastQuery { get; private set; }

    public int ReadCount { get; private set; }

    public Exception? Failure { get; set; }

    public Task<IReadOnlyList<AdUserRecord>> ReadEmployeesAsync(AdSearchQuery query, CancellationToken cancellationToken = default)
    {
        LastQuery = query;
        ReadCount++;
        if (Failure is not null)
        {
            throw Failure;
        }

        return Task.FromResult(_records);
    }

    public Task<IReadOnlySet<string>> ReadGroupMembershipAsync(string account, CancellationToken cancellationToken = default)
    {
        if (Failure is not null)
        {
            throw Failure;
        }

        return Task.FromResult<IReadOnlySet<string>>(new HashSet<string>(StringComparer.Ordinal));
    }

    public static StandInDirectory WithDeclaredFixture()
    {
        return new StandInDirectory(new[]
        {
            new AdUserRecord
            {
                AdUserId = "lgomez",
                DisplayName = "Laura Gomez",
                JobTitle = "HR Director",
                Department = "Human Resources",
                Office = "Madrid",
                Email = "laura.gomez@cubacorp.example",
                Extension = "4101"
            },
            new AdUserRecord
            {
                AdUserId = "mtorres",
                DisplayName = "Miguel Torres",
                JobTitle = null,
                Department = "IT",
                Office = "Madrid",
                Email = "miguel.torres@cubacorp.example",
                Extension = null
            },
            new AdUserRecord
            {
                AdUserId = "jperez",
                DisplayName = "Juan Perez",
                JobTitle = "Engineer",
                Department = "IT",
                Office = "Havana",
                Email = "juan.perez@cubacorp.example",
                Extension = null
            }
        });
    }
}

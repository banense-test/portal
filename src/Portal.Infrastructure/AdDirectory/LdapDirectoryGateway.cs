using System.DirectoryServices.Protocols;
using System.Net;
using System.Text;

namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// CLS-026 LdapDirectoryGateway — implements INT-009 for COMP-010 AD Directory Gateway.
/// The only code in the portal that speaks to Active Directory: read only, never writes
/// (CON-006), criteria pushed into the LDAP filter (SS-09), settings from configuration
/// placeholders (CON-017). An absent attribute maps to null, never to a default (R001).
/// </summary>
public sealed class LdapDirectoryGateway : IADDirectoryRead
{
    internal const string AttrAccount = "sAMAccountName";
    internal const string AttrDisplayName = "displayName";
    internal const string AttrJobTitle = "title";
    internal const string AttrDepartment = "department";
    internal const string AttrOffice = "physicalDeliveryOfficeName";
    internal const string AttrEmail = "mail";
    internal const string AttrExtension = "telephoneNumber";
    internal const string AttrMemberOf = "memberOf";

    private static readonly string[] EmployeeAttributes =
    {
        AttrAccount, AttrDisplayName, AttrJobTitle, AttrDepartment,
        AttrOffice, AttrEmail, AttrExtension
    };

    private readonly LdapDirectoryOptions _options;

    public LdapDirectoryGateway(LdapDirectoryOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public Task<IReadOnlyList<AdUserRecord>> ReadEmployeesAsync(AdSearchQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return Task.Run<IReadOnlyList<AdUserRecord>>(() => ReadEmployees(query), cancellationToken);
    }

    public Task<IReadOnlySet<string>> ReadGroupMembershipAsync(string account, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(account))
        {
            throw new ArgumentException("An account is required.", nameof(account));
        }

        return Task.Run<IReadOnlySet<string>>(() => ReadGroups(account), cancellationToken);
    }

    /// <summary>
    /// Build the LDAP filter for one query. Every criterion is pushed into the filter so
    /// the directory — not the portal — does the matching (SS-09, NFR-001).
    /// </summary>
    public static string BuildFilter(AdSearchQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        var parts = new List<string> { "(objectCategory=person)", "(objectClass=user)" };

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            var value = EscapeAssertionValue(query.Name.Trim());
            parts.Add($"(|(displayName=*{value}*)(cn=*{value}*)({AttrAccount}=*{value}*))");
        }

        if (!string.IsNullOrWhiteSpace(query.Department))
        {
            parts.Add($"({AttrDepartment}={EscapeAssertionValue(query.Department.Trim())})");
        }

        if (!string.IsNullOrWhiteSpace(query.Office))
        {
            parts.Add($"({AttrOffice}={EscapeAssertionValue(query.Office.Trim())})");
        }

        if (query.Accounts is { Count: > 0 } accounts)
        {
            var clauses = accounts
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => $"({AttrAccount}={EscapeAssertionValue(a.Trim())})")
                .ToArray();

            if (clauses.Length > 0)
            {
                parts.Add(clauses.Length == 1 ? clauses[0] : $"(|{string.Concat(clauses)})");
            }
        }

        return $"(&{string.Concat(parts)})";
    }

    /// <summary>
    /// RFC 4515 assertion-value escaping: an LDAP filter is never assembled from raw input.
    /// </summary>
    public static string EscapeAssertionValue(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            switch (character)
            {
                case '\\': builder.Append("\\5c"); break;
                case '*': builder.Append("\\2a"); break;
                case '(': builder.Append("\\28"); break;
                case ')': builder.Append("\\29"); break;
                case '\0': builder.Append("\\00"); break;
                default: builder.Append(character); break;
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Map the raw attribute values of one directory entry to an AdUserRecord. A null or
    /// blank attribute stays null — no default value is invented (R001).
    /// </summary>
    public static AdUserRecord MapUser(
        string account,
        string? displayName,
        string? jobTitle,
        string? department,
        string? office,
        string? email,
        string? extension)
    {
        return new AdUserRecord
        {
            AdUserId = account,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? account : displayName,
            JobTitle = NullIfBlank(jobTitle),
            Department = NullIfBlank(department),
            Office = NullIfBlank(office),
            Email = NullIfBlank(email),
            Extension = NullIfBlank(extension)
        };
    }

    private IReadOnlyList<AdUserRecord> ReadEmployees(AdSearchQuery query)
    {
        try
        {
            using var connection = OpenConnection();
            var request = new SearchRequest(_options.BaseDn, BuildFilter(query), SearchScope.Subtree, EmployeeAttributes);
            var response = (SearchResponse)connection.SendRequest(request);

            var records = new List<AdUserRecord>(response.Entries.Count);
            foreach (SearchResultEntry entry in response.Entries)
            {
                var account = ReadAttribute(entry, AttrAccount);
                if (account is null)
                {
                    continue;
                }

                records.Add(MapUser(
                    account,
                    ReadAttribute(entry, AttrDisplayName),
                    ReadAttribute(entry, AttrJobTitle),
                    ReadAttribute(entry, AttrDepartment),
                    ReadAttribute(entry, AttrOffice),
                    ReadAttribute(entry, AttrEmail),
                    ReadAttribute(entry, AttrExtension)));
            }

            return records;
        }
        catch (DirectoryException exception)
        {
            throw new DirectoryReadUnavailableException("The Active Directory read failed.", exception);
        }
    }

    private IReadOnlySet<string> ReadGroups(string account)
    {
        try
        {
            using var connection = OpenConnection();
            var filter = $"(&(objectCategory=person)(objectClass=user)({AttrAccount}={EscapeAssertionValue(account)}))";
            var request = new SearchRequest(_options.BaseDn, filter, SearchScope.Subtree, AttrMemberOf);
            var response = (SearchResponse)connection.SendRequest(request);

            var groups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (SearchResultEntry entry in response.Entries)
            {
                foreach (var value in ReadAttributes(entry, AttrMemberOf))
                {
                    groups.Add(value);
                }
            }

            return groups;
        }
        catch (DirectoryException exception)
        {
            throw new DirectoryReadUnavailableException("The Active Directory group read failed.", exception);
        }
    }

    private LdapConnection OpenConnection()
    {
        var identifier = _options.Port > 0
            ? new LdapDirectoryIdentifier(_options.Host, _options.Port, fullyQualifiedDnsHostName: true, connectionless: false)
            : new LdapDirectoryIdentifier(_options.Host, fullyQualifiedDnsHostName: true, connectionless: false);

        var connection = new LdapConnection(identifier)
        {
            AuthType = AuthType.Basic
        };
        connection.SessionOptions.ProtocolVersion = 3;
        connection.SessionOptions.SecureSocketLayer = _options.UseTls;
        connection.Bind(new NetworkCredential(_options.BindAccount, _options.BindPassword));
        return connection;
    }

    private static string? ReadAttribute(SearchResultEntry entry, string attributeName)
    {
        foreach (var value in ReadAttributes(entry, attributeName))
        {
            return value;
        }

        return null;
    }

    private static IEnumerable<string> ReadAttributes(SearchResultEntry entry, string attributeName)
    {
        if (!entry.Attributes.Contains(attributeName))
        {
            yield break;
        }

        var values = entry.Attributes[attributeName].GetValues(typeof(string));
        foreach (var value in values)
        {
            if (value is string text && !string.IsNullOrWhiteSpace(text))
            {
                yield return text;
            }
        }
    }

    private static string? NullIfBlank(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value;
}

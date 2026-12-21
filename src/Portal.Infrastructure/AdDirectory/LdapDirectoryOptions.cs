namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// CON-017: the LDAP connection settings are placeholder values held in configuration.
/// Infrastructure writes the real host, bind account and base DN at deployment.
/// No real corporate endpoint and no secret appears in source (CON-017, CON-015).
/// </summary>
public sealed class LdapDirectoryOptions
{
    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 389;

    public string BindAccount { get; set; } = string.Empty;

    public string BindPassword { get; set; } = string.Empty;

    public string BaseDn { get; set; } = string.Empty;

    public bool UseTls { get; set; }
}

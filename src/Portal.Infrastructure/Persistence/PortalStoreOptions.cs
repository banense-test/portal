namespace Portal.Infrastructure.Persistence;

/// <summary>
/// CON-017: the store connection string is a placeholder held in configuration.
/// Infrastructure writes the real one at deployment.
/// </summary>
public sealed class PortalStoreOptions
{
    public string ConnectionString { get; set; } = string.Empty;
}

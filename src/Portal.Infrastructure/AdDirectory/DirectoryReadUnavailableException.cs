namespace Portal.Infrastructure.AdDirectory;

/// <summary>
/// The directory could not be read. The caller renders the no-connection state and
/// caches nothing — no local copy of employee data exists (CON-006, AC-005).
/// </summary>
public sealed class DirectoryReadUnavailableException : Exception
{
    public DirectoryReadUnavailableException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

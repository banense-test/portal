using Portal.Infrastructure.AdDirectory;

namespace Portal.Api.Directory;

/// <summary>
/// INT-005 DirectorySearch — offered by COMP-006 Directory Search.
/// </summary>
public interface IDirectorySearch
{
    /// <summary>
    /// Search AD by name, department or office, join the worker category by AD user id
    /// and apply the category filter when given. Throws DirectoryReadUnavailableException
    /// when the directory cannot be read — the view shows no connection and caches nothing.
    /// </summary>
    Task<IReadOnlyList<DirectoryEntry>> SearchAsync(DirectoryCriteria criteria, CancellationToken cancellationToken = default);
}

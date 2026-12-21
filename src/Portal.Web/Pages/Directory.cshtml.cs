using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Directory;
using Portal.Api.Identity;
using Portal.Domain.Directory;
using Portal.Infrastructure.AdDirectory;

namespace Portal.Web.Pages;

/// <summary>One rendered cell of the directory: an absent value renders empty, never a default (R001, CON-005).</summary>
public sealed record DirectoryCell(string? Value)
{
    /// <summary>The em dash the UI patterns reserve for an absent value — empty, never a zero.</summary>
    public string Display => string.IsNullOrWhiteSpace(Value) ? "\u2014" : Value!;

    public override string ToString() => Display;
}

/// <summary>One entry of the colleague list: the six AD-owned fields plus the category (FR-007).</summary>
public sealed record DirectoryRow(
    DirectoryCell Name,
    DirectoryCell JobTitle,
    DirectoryCell Department,
    DirectoryCell Office,
    DirectoryCell Email,
    DirectoryCell Extension,
    DirectoryCell Category);

/// <summary>
/// CLS-004 DirectoryView — the directory screen. Searches through INT-005 only; an absent
/// attribute renders empty, and a failed directory read shows the no-connection message
/// with nothing cached (R001, AC-005, CON-006). The session-expired refusal (SS-01) is an
/// inline state of this view: nothing is read and nothing is rendered (refusal contract).
/// </summary>
public class DirectoryModel : PageModel
{
    private readonly IDirectorySearch _directory;
    private readonly IAuthorisation _authorisation;

    public DirectoryModel(IDirectorySearch directory, IAuthorisation authorisation)
    {
        _directory = directory ?? throw new ArgumentNullException(nameof(directory));
        _authorisation = authorisation ?? throw new ArgumentNullException(nameof(authorisation));
    }

    public static IReadOnlyList<(string Text, WorkerCategory Value)> CategoryOptions { get; } =
        WorkerCategoryList.All.Select(category => (WorkerCategoryList.ToStoredValue(category), category)).ToList();

    public Caller? Caller { get; private set; }

    public IReadOnlyList<DirectoryRow> Entries { get; private set; } = Array.Empty<DirectoryRow>();

    public bool NoConnection { get; private set; }

    /// <summary>SS-01: the session carries no authenticated AD account — re-authenticate, nothing read.</summary>
    public bool SessionExpired { get; private set; }

    [BindProperty(SupportsGet = true)] public string? Name { get; set; }

    [BindProperty(SupportsGet = true)] public string? Department { get; set; }

    [BindProperty(SupportsGet = true)] public string? Office { get; set; }

    [BindProperty(SupportsGet = true)] public string? Category { get; set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(User, cancellationToken);

    public async Task LoadAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        try
        {
            Caller = await _authorisation.ResolveCallerAsync(principal, cancellationToken).ConfigureAwait(false);
        }
        catch (UnauthenticatedCallerException)
        {
            // SS-01: the refusal contract's session-expired state — nothing is read, nothing is cached.
            SessionExpired = true;
            return;
        }

        WorkerCategory? categoryFilter = null;
        if (!string.IsNullOrWhiteSpace(Category) && WorkerCategoryList.TryParse(Category, out var parsed))
        {
            categoryFilter = parsed;
        }

        var criteria = new DirectoryCriteria
        {
            Name = string.IsNullOrWhiteSpace(Name) ? null : Name.Trim(),
            Department = string.IsNullOrWhiteSpace(Department) ? null : Department.Trim(),
            Office = string.IsNullOrWhiteSpace(Office) ? null : Office.Trim(),
            Category = categoryFilter
        };

        try
        {
            var entries = await _directory.SearchAsync(criteria, cancellationToken).ConfigureAwait(false);

            Entries = entries
                .Select(entry => new DirectoryRow(
                    new DirectoryCell(entry.Name),
                    new DirectoryCell(entry.JobTitle),
                    new DirectoryCell(entry.Department),
                    new DirectoryCell(entry.Office),
                    new DirectoryCell(entry.Email),
                    new DirectoryCell(entry.Extension),
                    new DirectoryCell(entry.Category is { } category ? WorkerCategoryList.ToStoredValue(category) : null)))
                .ToList();
        }
        catch (DirectoryReadUnavailableException)
        {
            // AC-005: the directory needs the network; nothing is copied locally.
            NoConnection = true;
            Entries = Array.Empty<DirectoryRow>();
        }
    }
}

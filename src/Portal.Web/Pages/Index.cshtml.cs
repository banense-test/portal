using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Portal.Web.Pages;

/// <summary>
/// The root request hands over to CLS-002 ClockingView: the clocking view is the first screen
/// after sign-in (Design Model, navigation map — SignIn to Home; AC-004: one button, no
/// training). This page renders no state of its own.
/// </summary>
public class IndexModel : PageModel
{
    public IActionResult OnGet() => Redirect("/Clocking");
}

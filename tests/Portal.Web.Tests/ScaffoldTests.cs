using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Web.Pages;
using Xunit;

namespace Portal.Web.Tests;

/// <summary>
/// The root request hands over to CLS-002 ClockingView: the clocking view is the first screen
/// after sign-in (Design Model, navigation map — SignIn to Home; AC-004).
/// </summary>
public class LandingRouteTests
{
    [Fact]
    public void The_root_request_hands_over_to_the_clocking_view()
    {
        var page = new IndexModel();
        page.PageContext = new PageContext { HttpContext = new DefaultHttpContext() };

        var result = page.OnGet();

        var redirect = Assert.IsType<RedirectResult>(result);
        Assert.Equal("/Clocking", redirect.Url);
    }
}

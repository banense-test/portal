using Portal.Web.Pages;
using Xunit;

namespace Portal.Web.Tests;

public class ScaffoldTests
{
    [Fact]
    public void IndexPageModel_is_constructible()
    {
        Assert.NotNull(new IndexModel());
    }
}

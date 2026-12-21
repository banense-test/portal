using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Portal.Api.Export;
using Portal.Api.Identity;
using Portal.Web.Pages.HrClocking;
using Xunit;

namespace Portal.Tests.Unit;

/// <summary>
/// CLS-007 ClockingReportPage — the two refusals the refusal contract separates: SS-01 (the
/// session carries no authenticated AD account claim) renders the session-expired state, and
/// SS-02 (an authenticated caller outside the HR AD group) renders the HR-only refusal. One
/// message per answer, stated once (Design Model, UI Patterns — failure notice names its cause).
/// </summary>
public class ReportSessionRefusalTests
{
    private static ReportModel Page(SpyClockingExport export, ClaimsPrincipal principal)
    {
        var page = new ReportModel(export, new PortalAuthorizer(new PortalIdentityOptions { HrGroupClaimValue = "Portal-HR" }))
        {
            Year = 2026,
            Month = 6
        };
        page.PageContext = new PageContext { HttpContext = new DefaultHttpContext { User = principal } };
        return page;
    }

    private static ClaimsPrincipal NoAccountClaim()
        => new(new ClaimsIdentity(new[] { new Claim("name", "Nobody") }, "oidc"));

    private static ClaimsPrincipal Employee()
        => new(new ClaimsIdentity(new[] { new Claim("sAMAccountName", "mtorres") }, "oidc"));

    [Fact]
    public async Task A_report_request_from_a_session_with_no_account_claim_renders_the_session_expired_state()
    {
        var spy = new SpyClockingExport();
        var page = Page(spy, NoAccountClaim());

        var result = await page.OnGetAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.SessionExpired);
        Assert.False(page.Refused);
        Assert.False(page.MonthRefused);
        Assert.Equal(0, spy.Calls);
    }

    [Fact]
    public async Task The_export_action_from_a_session_with_no_account_claim_renders_the_session_expired_state()
    {
        var spy = new SpyClockingExport();
        var page = Page(spy, NoAccountClaim());

        var result = await page.OnGetExportAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.SessionExpired);
        Assert.False(page.Refused);
        Assert.Equal(0, spy.Calls);
    }

    [Fact]
    public async Task An_authenticated_caller_outside_the_HR_group_renders_the_HR_only_refusal_and_not_the_session_expired_state()
    {
        var spy = new SpyClockingExport();
        var page = Page(spy, Employee());

        var result = await page.OnGetAsync(CancellationToken.None);

        Assert.IsType<PageResult>(result);
        Assert.True(page.Refused);
        Assert.False(page.SessionExpired);
        Assert.Equal(0, spy.Calls);
    }

    private sealed class SpyClockingExport : IClockingExport
    {
        public int Calls { get; private set; }

        public Task<ExportResult> ExportMonthAsync(int year, int month, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(new ExportResult
            {
                FileName = $"clocking-{year:D4}-{month:D2}.csv",
                RowCount = 0,
                Csv = new MemoryStream()
            });
        }
    }
}

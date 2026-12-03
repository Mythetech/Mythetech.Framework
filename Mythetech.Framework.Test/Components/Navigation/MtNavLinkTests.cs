using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework.Components.Navigation;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Navigation;

public class MtNavLinkTests : BunitContext
{
    public MtNavLinkTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Theory(DisplayName = "An exact link is active on its own path, with or without a query string or fragment")]
    [InlineData("/households", "/households")]
    [InlineData("/households", "/households?household=h1")]
    [InlineData("/households", "/households#top")]
    [InlineData("/households/", "/households")]
    [InlineData("/search?tab=1", "/search?tab=2")]
    public void All_IsActiveOnItsPath(string href, string current)
    {
        IsActive(href, NavLinkMatch.All, current).ShouldBeTrue();
    }

    [Theory(DisplayName = "An exact link is not active on another path")]
    [InlineData("/households", "/households/h1")]
    [InlineData("/households", "/households-archive")]
    [InlineData("/households", "/intakes?households=1")]
    public void All_IsNotActiveElsewhere(string href, string current)
    {
        IsActive(href, NavLinkMatch.All, current).ShouldBeFalse();
    }

    [Theory(DisplayName = "A prefix link is active on its path and below it, the query string and fragment included")]
    [InlineData("/households", "/households")]
    [InlineData("/households", "/households/h1")]
    [InlineData("/households", "/households?household=h1")]
    [InlineData("/households", "/households#top")]
    [InlineData("/households/", "/households/h1")]
    public void Prefix_IsActiveOnItsPathAndBelow(string href, string current)
    {
        IsActive(href, NavLinkMatch.Prefix, current).ShouldBeTrue();
    }

    [Theory(DisplayName = "A prefix link is not active on a path that only starts with the same characters")]
    [InlineData("/house", "/households")]
    [InlineData("/households", "/households-archive")]
    [InlineData("/households", "/households.json")]
    public void Prefix_IsNotActiveOnALongerName(string href, string current)
    {
        IsActive(href, NavLinkMatch.Prefix, current).ShouldBeFalse();
    }

    [Fact(DisplayName = "A link becomes active when the location changes to its path")]
    public void Link_FollowsLocationChanges()
    {
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/intakes");
        var cut = Render<MtNavLink>(p => p
            .Add(x => x.Href, "/households")
            .Add(x => x.Icon, "home")
            .Add(x => x.Text, "Households")
            .Add(x => x.Match, NavLinkMatch.All));

        navigation.NavigateTo("/households?household=h1");

        cut.WaitForAssertion(() => cut.Find("a").ClassList.ShouldContain("active"));
    }

    [Fact(DisplayName = "A link passes the caller's attributes to its anchor")]
    public void Link_PassesUnmatchedAttributes()
    {
        var cut = RenderLink(collapsed: false, text: "Home", p => p.AddUnmatched("data-testid", "nav-home"));

        cut.Find("a").GetAttribute("data-testid").ShouldBe("nav-home");
    }

    [Fact(DisplayName = "A collapsed link is named by its text")]
    public void CollapsedLink_IsNamedByItsText()
    {
        var cut = RenderLink(collapsed: true, text: "Home");

        cut.Find("a").GetAttribute("aria-label").ShouldBe("Home");
    }

    [Fact(DisplayName = "A collapsed link keeps a name the caller gives it")]
    public void CollapsedLink_KeepsCallersName()
    {
        var cut = RenderLink(collapsed: true, text: "Home", p => p.AddUnmatched("aria-label", "Go home"));

        cut.Find("a").GetAttribute("aria-label").ShouldBe("Go home");
    }

    [Fact(DisplayName = "An expanded link isn't given an aria-label")]
    public void ExpandedLink_HasNoAriaLabel()
    {
        var cut = RenderLink(collapsed: false, text: "Home");

        cut.Find("a").HasAttribute("aria-label").ShouldBeFalse();
    }

    [Fact(DisplayName = "A collapsed link with no text isn't given an empty name")]
    public void CollapsedLink_WithoutText_HasNoAriaLabel()
    {
        var cut = RenderLink(collapsed: true, text: "");

        cut.Find("a").HasAttribute("aria-label").ShouldBeFalse();
    }

    private IRenderedComponent<MtNavLink> RenderLink(bool collapsed, string text, Action<ComponentParameterCollectionBuilder<MtNavLink>>? extra = null)
    {
        Render<MudPopoverProvider>();
        return Render<MtNavLink>(p =>
        {
            p.Add(x => x.Href, "/home")
                .Add(x => x.Icon, "home")
                .Add(x => x.Text, text)
                .Add(x => x.IsCollapsed, collapsed);
            extra?.Invoke(p);
        });
    }

    private bool IsActive(string href, NavLinkMatch match, string current)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(current);
        var cut = Render<MtNavLink>(p => p
            .Add(x => x.Href, href)
            .Add(x => x.Icon, "home")
            .Add(x => x.Text, "Households")
            .Add(x => x.Match, match));

        return cut.Find("a").ClassList.Contains("active");
    }
}

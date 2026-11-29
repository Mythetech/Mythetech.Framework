using Bunit;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework.Components.Buttons;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Buttons;

public class IconButtonTooltipTests : BunitContext
{
    public IconButtonTooltipTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Render<MudPopoverProvider>();
    }

    [Fact(DisplayName = "An icon button's tooltip is primary unless told otherwise")]
    public void Tooltip_DefaultsToPrimary()
    {
        var cut = Render<MtIconButton>(p => p
            .Add(x => x.Icon, "home")
            .Add(x => x.Tooltip, "Home"));

        cut.FindComponent<MudTooltip>().Instance.Color.ShouldBe(Color.Primary);
    }

    [Fact(DisplayName = "An icon button passes a supplied tooltip color to its tooltip")]
    public void Tooltip_UsesSuppliedColor()
    {
        var cut = Render<MtIconButton>(p => p
            .Add(x => x.Icon, "home")
            .Add(x => x.Tooltip, "Home")
            .Add(x => x.TooltipColor, Color.Default));

        cut.FindComponent<MudTooltip>().Instance.Color.ShouldBe(Color.Default);
    }

    [Fact(DisplayName = "An icon button with a tooltip is named by it")]
    public void Tooltip_NamesTheButton()
    {
        var cut = Render<MtIconButton>(p => p
            .Add(x => x.Icon, "home")
            .Add(x => x.Tooltip, "Home"));

        cut.Find("button").GetAttribute("aria-label").ShouldBe("Home");
    }

    [Fact(DisplayName = "An icon button keeps a name the caller gives it over its tooltip")]
    public void AriaLabel_WinsOverTheTooltip()
    {
        var cut = Render<MtIconButton>(p => p
            .Add(x => x.Icon, "home")
            .Add(x => x.Tooltip, "Home")
            .AddUnmatched("aria-label", "Go home"));

        cut.Find("button").GetAttribute("aria-label").ShouldBe("Go home");
    }

    [Fact(DisplayName = "An icon button passes the caller's other attributes to its button")]
    public void UnmatchedAttributes_ReachTheButton()
    {
        var cut = Render<MtIconButton>(p => p
            .Add(x => x.Icon, "home")
            .AddUnmatched("data-testid", "home-button")
            .AddUnmatched("aria-label", "Home"));

        var button = cut.Find("button");
        button.GetAttribute("data-testid").ShouldBe("home-button");
        button.GetAttribute("aria-label").ShouldBe("Home");
    }

    [Fact(DisplayName = "An icon button without a tooltip or a name has no aria-label")]
    public void NoTooltip_LeavesTheButtonUnnamed()
    {
        var cut = Render<MtIconButton>(p => p.Add(x => x.Icon, "home"));

        cut.Find("button").HasAttribute("aria-label").ShouldBeFalse();
    }
}

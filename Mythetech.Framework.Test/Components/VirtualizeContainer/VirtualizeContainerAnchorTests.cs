using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Interop;
using MudBlazor.Services;
using Mythetech.Framework.Components.VirtualizeContainer;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Components.VirtualizeContainer;

public class VirtualizeContainerAnchorTests : BunitContext
{
    public VirtualizeContainerAnchorTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;

        var observer = Substitute.For<IResizeObserver>();
        observer.Observe(Arg.Any<ElementReference>()).Returns(new BoundingClientRect { Width = 200, Height = 300 });
        var factory = Substitute.For<IResizeObserverFactory>();
        factory.Create().Returns(observer);
        Services.AddSingleton(factory);
    }

    [Fact(DisplayName = "A list anchored to its end still renders its items")]
    public void AnchorToEnd_RendersItems()
    {
        var cut = RenderContainer(itemCount: 3, anchorToEnd: true);

        cut.FindComponents<Virtualize<string>>().ShouldHaveSingleItem();
        cut.Markup.ShouldContain("Item 3");
    }

#if NET11_0_OR_GREATER
    [Fact(DisplayName = "A list anchored to its end follows its end and opens at its last item")]
    public void AnchorToEnd_FollowsEndFromLastItem()
    {
        var cut = RenderContainer(itemCount: 50, anchorToEnd: true);

        var virtualize = cut.FindComponent<Virtualize<string>>().Instance;
        virtualize.AnchorMode.ShouldBe(VirtualizeAnchorMode.End);
        virtualize.InitialItemIndex.ShouldBe(49);
    }

    [Fact(DisplayName = "A list not anchored to its end keeps Virtualize's own anchoring and opens at the top")]
    public void NotAnchoredToEnd_KeepsDefaults()
    {
        var cut = RenderContainer(itemCount: 50, anchorToEnd: false);

        var virtualize = cut.FindComponent<Virtualize<string>>().Instance;
        virtualize.AnchorMode.ShouldBe(VirtualizeAnchorMode.Start);
        virtualize.InitialItemIndex.ShouldBe(0);
    }
#endif

    private IRenderedComponent<VirtualizeContainer<string>> RenderContainer(int itemCount, bool anchorToEnd)
        => Render<VirtualizeContainer<string>>(parameters => parameters
            .Add(p => p.Items, Enumerable.Range(1, itemCount).Select(i => $"Item {i}").ToList())
            .Add(p => p.AnchorToEnd, anchorToEnd)
            .Add(p => p.ChildContent, (RenderFragment<string>)(item => builder => builder.AddContent(0, item))));
}

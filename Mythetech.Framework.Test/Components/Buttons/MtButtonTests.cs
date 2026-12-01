using Bunit;
using MudBlazor.Services;
using Mythetech.Framework.Components.Buttons;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Buttons;

public class MtButtonTests : BunitContext
{
    public MtButtonTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "A button passes the caller's attributes to its button")]
    public void UnmatchedAttributes_ReachTheButton()
    {
        var cut = Render<MtButton>(p => p
            .Add(x => x.Text, "Save")
            .AddUnmatched("data-testid", "save")
            .AddUnmatched("aria-label", "Save file"));

        cut.Find("button").GetAttribute("data-testid").ShouldBe("save");
        cut.Find("button").GetAttribute("aria-label").ShouldBe("Save file");
    }

    [Fact(DisplayName = "A button keeps its Class alongside the caller's attributes")]
    public void Class_AndUnmatchedAttributes_BothApply()
    {
        var cut = Render<MtButton>(p => p
            .Add(x => x.Text, "Save")
            .Add(x => x.Class, "my-btn")
            .AddUnmatched("data-testid", "save"));

        cut.Find("button").ClassList.ShouldContain("my-btn");
        cut.Find("button").GetAttribute("data-testid").ShouldBe("save");
    }
}

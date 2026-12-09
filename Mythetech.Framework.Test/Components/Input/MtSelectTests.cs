using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor.Services;
using Mythetech.Framework.Components.Input;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Input;

public class MtSelectTests : BunitContext
{
    public MtSelectTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<MtSelect<string>> RenderSelect(bool readOnly = false, bool disabled = false) =>
        Render<MtSelect<string>>(parameters => parameters
            .Add(p => p.Value, "a")
            .Add(p => p.Label, "Document")
            .Add(p => p.ReadOnly, readOnly)
            .Add(p => p.Disabled, disabled)
            .Add(p => p.ChildContent, (RenderFragment)(builder =>
            {
                builder.OpenComponent<MtSelectItem<string>>(0);
                builder.AddAttribute(1, nameof(MtSelectItem<string>.Value), "a");
                builder.CloseComponent();
                builder.OpenComponent<MtSelectItem<string>>(2);
                builder.AddAttribute(3, nameof(MtSelectItem<string>.Value), "b");
                builder.CloseComponent();
            })));

    private static bool IsOpen(IRenderedComponent<MtSelect<string>> cut) =>
        cut.Find(".mt-select").ClassList.Contains("mt-sel-open");

    [Fact(DisplayName = "Clicking an editable select opens it")]
    public async Task Click_Editable_Opens()
    {
        var cut = RenderSelect();

        await cut.Find(".mt-select").ClickAsync(new MouseEventArgs());

        IsOpen(cut).ShouldBeTrue();
    }

    [Fact(DisplayName = "Clicking a read-only select does not open it")]
    public async Task Click_ReadOnly_StaysClosed()
    {
        var cut = RenderSelect(readOnly: true);

        await cut.Find(".mt-select").ClickAsync(new MouseEventArgs());

        IsOpen(cut).ShouldBeFalse();
    }

    [Theory(DisplayName = "The keyboard does not open a read-only select")]
    [InlineData("Enter")]
    [InlineData(" ")]
    [InlineData("ArrowDown")]
    public async Task Keyboard_ReadOnly_StaysClosed(string key)
    {
        var cut = RenderSelect(readOnly: true);

        await cut.Find(".mt-select").KeyDownAsync(new KeyboardEventArgs { Key = key });

        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "A read-only select stays focusable and is not dimmed")]
    public void ReadOnly_FocusableAndNotDimmed()
    {
        var cut = RenderSelect(readOnly: true);

        var root = cut.Find(".mt-select");
        root.GetAttribute("tabindex").ShouldBe("0");
        root.ClassList.ShouldContain("mt-sel-readonly");
        root.ClassList.ShouldNotContain("mt-sel-disabled");
    }

    [Fact(DisplayName = "An open select closes when it becomes read-only")]
    public async Task Open_BecomesReadOnly_Closes()
    {
        var cut = RenderSelect();
        await cut.Find(".mt-select").ClickAsync(new MouseEventArgs());

        cut.Render(parameters => parameters.Add(p => p.ReadOnly, true));

        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "An open select closes when it becomes disabled")]
    public async Task Open_BecomesDisabled_Closes()
    {
        var cut = RenderSelect();
        await cut.Find(".mt-select").ClickAsync(new MouseEventArgs());

        cut.Render(parameters => parameters.Add(p => p.Disabled, true));

        IsOpen(cut).ShouldBeFalse();
    }

    private static async Task PickSecondItemAsync(IRenderedComponent<MtSelect<string>> cut)
    {
        await cut.Find(".mt-select").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown" });
        await cut.Find(".mt-select").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown" });
        await cut.Find(".mt-select").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
    }

    [Fact(DisplayName = "A parent render that repeats the old Value keeps the picked item")]
    public async Task ParentRender_WithUnchangedValue_KeepsPick()
    {
        var cut = RenderSelect();

        await PickSecondItemAsync(cut);
        cut.Render(parameters => parameters.Add(p => p.Value, "a"));

        cut.Find(".mt-sel-display").TextContent.Trim().ShouldBe("b");
    }

    [Fact(DisplayName = "A new Value from the parent replaces the picked item")]
    public async Task ParentRender_WithNewValue_ReplacesPick()
    {
        var cut = RenderSelect();

        await PickSecondItemAsync(cut);
        cut.Render(parameters => parameters.Add(p => p.Value, "b"));
        cut.Render(parameters => parameters.Add(p => p.Value, "a"));

        cut.Find(".mt-sel-display").TextContent.Trim().ShouldBe("a");
    }

    [Fact(DisplayName = "Shows the picked item when the parent only listens to ValueChanged")]
    public async Task UnboundValue_ShowsPick()
    {
        var sent = new List<string>();
        var cut = Render<MtSelect<string>>(parameters => parameters
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, sent.Add))
            .Add(p => p.ChildContent, (RenderFragment)(builder =>
            {
                builder.OpenComponent<MtSelectItem<string>>(0);
                builder.AddAttribute(1, nameof(MtSelectItem<string>.Value), "a");
                builder.CloseComponent();
                builder.OpenComponent<MtSelectItem<string>>(2);
                builder.AddAttribute(3, nameof(MtSelectItem<string>.Value), "b");
                builder.CloseComponent();
            })));

        await PickSecondItemAsync(cut);

        sent.ShouldBe(["b"]);
        cut.Find(".mt-sel-display").TextContent.Trim().ShouldBe("b");
    }
}

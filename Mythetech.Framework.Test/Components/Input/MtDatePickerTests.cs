using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework.Components.Input;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Input;

public class MtDatePickerTests : BunitContext
{
    private static readonly DateTime March15 = new(2026, 3, 15);

    private readonly IRenderedComponent<MudPopoverProvider> _popovers;
    private readonly List<DateTime?> _sent = [];

    public MtDatePickerTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        _popovers = Render<MudPopoverProvider>();
    }

    private IRenderedComponent<MtDatePicker> RenderPicker(Action<ComponentParameterCollectionBuilder<MtDatePicker>>? configure = null) =>
        Render<MtDatePicker>(parameters =>
        {
            parameters
                .Add(p => p.Label, "From")
                .Add(p => p.DateFormat, "yyyy-MM-dd")
                .Add(p => p.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, d => _sent.Add(d)));
            configure?.Invoke(parameters);
        });

    private static bool IsOpen(IRenderedComponent<MtDatePicker> cut) =>
        cut.Find(".mt-date-picker").ClassList.Contains("mt-dp-open");

    private IElement DayButton(int day) =>
        _popovers.FindAll(".mud-picker-calendar-day")
            .Single(b => b.TextContent.Trim() == day.ToString()
                && !b.ClassList.Contains("mud-hidden")
                && !b.ClassList.Contains("mud-adjacent-month"));

    [Fact(DisplayName = "Shows the value in the date format")]
    public void Value_ShownInDateFormat()
    {
        var cut = RenderPicker(p => p.Add(x => x.Value, March15));

        cut.Find(".mt-dp-display").TextContent.Trim().ShouldBe("2026-03-15");
    }

    [Fact(DisplayName = "Shows the placeholder when there is no date")]
    public void NoValue_ShowsPlaceholder()
    {
        var cut = RenderPicker(p => p.Add(x => x.Placeholder, "Any day"));

        cut.Find(".mt-dp-placeholder").TextContent.ShouldBe("Any day");
    }

    [Fact(DisplayName = "Shows a new value from the parent")]
    public void ParentValueChange_Shown()
    {
        var cut = RenderPicker(p => p.Add(x => x.Value, March15));

        cut.Render(p => p.Add(x => x.Value, new DateTime(2026, 4, 1)));

        cut.Find(".mt-dp-display").TextContent.Trim().ShouldBe("2026-04-01");
    }

    [Fact(DisplayName = "Clicking opens the calendar on the selected month")]
    public async Task Click_OpensCalendar()
    {
        var cut = RenderPicker(p => p.Add(x => x.Value, March15));

        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        IsOpen(cut).ShouldBeTrue();
        DayButton(15).ClassList.ShouldContain("mud-selected");
    }

    [Fact(DisplayName = "Picking a day sends that date and closes the calendar")]
    public async Task PickDay_SendsDateAndCloses()
    {
        var cut = RenderPicker(p => p.Add(x => x.Value, March15));
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        await DayButton(20).ClickAsync(new MouseEventArgs());

        _sent.ShouldHaveSingleItem()!.Value.Date.ShouldBe(new DateTime(2026, 3, 20));
        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "A parent render that repeats the old Value keeps the picked date")]
    public async Task ParentRender_WithUnchangedValue_KeepsPick()
    {
        var cut = RenderPicker(p => p.Add(x => x.Value, March15));
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());
        await DayButton(20).ClickAsync(new MouseEventArgs());

        cut.Render(p => p.Add(x => x.Value, March15));

        cut.Find(".mt-dp-display").TextContent.Trim().ShouldBe("2026-03-20");
    }

    [Fact(DisplayName = "Shows the picked date when the parent only listens to ValueChanged")]
    public async Task UnboundValue_ShowsPick()
    {
        var cut = RenderPicker();
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        await DayButton(20).ClickAsync(new MouseEventArgs());

        var picked = _sent.ShouldHaveSingleItem()!.Value;
        picked.Day.ShouldBe(20);
        cut.Find(".mt-dp-display").TextContent.Trim().ShouldBe(picked.ToString("yyyy-MM-dd"));
    }

    [Theory(DisplayName = "Enter, Space and ArrowDown open the calendar")]
    [InlineData("Enter")]
    [InlineData(" ")]
    [InlineData("ArrowDown")]
    public async Task Keyboard_Opens(string key)
    {
        var cut = RenderPicker();

        await cut.Find(".mt-date-picker").KeyDownAsync(new KeyboardEventArgs { Key = key });

        IsOpen(cut).ShouldBeTrue();
    }

    [Fact(DisplayName = "Escape closes the calendar")]
    public async Task Escape_Closes()
    {
        var cut = RenderPicker();
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        await cut.Find(".mt-date-picker").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "Clear sends no date and does not open the calendar")]
    public async Task Clear_SendsNullWithoutOpening()
    {
        var cut = RenderPicker(p => p
            .Add(x => x.Value, March15)
            .Add(x => x.Clearable, true));

        await cut.Find(".mt-dp-clear").ClickAsync(new MouseEventArgs());

        _sent.ShouldBe([null]);
        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "The clear button keeps its place while there is no date")]
    public void Clear_NoValue_HiddenInPlace()
    {
        var cut = RenderPicker(p => p.Add(x => x.Clearable, true));

        cut.Find(".mt-dp-clear").ClassList.ShouldContain("mt-dp-clear-hidden");
    }

    [Fact(DisplayName = "A read-only picker hides its clear button")]
    public void ReadOnly_HidesClear()
    {
        var cut = RenderPicker(p => p
            .Add(x => x.Value, March15)
            .Add(x => x.Clearable, true)
            .Add(x => x.ReadOnly, true));

        cut.Find(".mt-dp-clear").ClassList.ShouldContain("mt-dp-clear-hidden");
    }

    [Fact(DisplayName = "A read-only picker does not open and stays focusable")]
    public async Task ReadOnly_StaysClosedAndFocusable()
    {
        var cut = RenderPicker(p => p.Add(x => x.ReadOnly, true));

        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());
        await cut.Find(".mt-date-picker").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        IsOpen(cut).ShouldBeFalse();
        cut.Find(".mt-date-picker").GetAttribute("tabindex").ShouldBe("0");
        cut.Find(".mt-date-picker").ClassList.ShouldNotContain("mt-dp-disabled");
    }

    [Fact(DisplayName = "A disabled picker does not open and leaves the tab order")]
    public async Task Disabled_StaysClosedAndUnfocusable()
    {
        var cut = RenderPicker(p => p.Add(x => x.Disabled, true));

        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        IsOpen(cut).ShouldBeFalse();
        cut.Find(".mt-date-picker").GetAttribute("tabindex").ShouldBe("-1");
    }

    [Fact(DisplayName = "An open picker closes when it becomes read-only")]
    public async Task Open_BecomesReadOnly_Closes()
    {
        var cut = RenderPicker();
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        cut.Render(p => p.Add(x => x.ReadOnly, true));

        IsOpen(cut).ShouldBeFalse();
    }

    [Fact(DisplayName = "The calendar opens below the field's left edge by default")]
    public async Task Calendar_DefaultsToBottomLeft()
    {
        var cut = RenderPicker();

        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        var popover = _popovers.Find(".mud-popover");
        popover.ClassList.ShouldContain("mud-popover-anchor-bottom-left");
        popover.ClassList.ShouldContain("mud-popover-top-left");
    }

    [Fact(DisplayName = "The calendar can open aligned to the field's right edge")]
    public async Task Calendar_AlignsRight()
    {
        var cut = RenderPicker(p => p
            .Add(x => x.AnchorOrigin, Origin.BottomRight)
            .Add(x => x.TransformOrigin, Origin.TopRight));

        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        var popover = _popovers.Find(".mud-popover");
        popover.ClassList.ShouldContain("mud-popover-anchor-bottom-right");
        popover.ClassList.ShouldContain("mud-popover-top-right");
    }

    [Fact(DisplayName = "Days before MinDate and after MaxDate cannot be picked")]
    public async Task MinMax_DisableOutsideDays()
    {
        var cut = RenderPicker(p => p
            .Add(x => x.Value, March15)
            .Add(x => x.MinDate, new DateTime(2026, 3, 10))
            .Add(x => x.MaxDate, new DateTime(2026, 3, 20)));
        await cut.Find(".mt-date-picker").ClickAsync(new MouseEventArgs());

        DayButton(9).HasAttribute("disabled").ShouldBeTrue();
        DayButton(21).HasAttribute("disabled").ShouldBeTrue();
        DayButton(10).HasAttribute("disabled").ShouldBeFalse();
    }
}

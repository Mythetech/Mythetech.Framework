using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework;
using Mythetech.Framework.Components.Input;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Input;

public class MtNumericFieldTests : BunitContext
{
    public MtNumericFieldTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "Renders with default value")]
    public void Renders_WithDefaultValue()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5));

        cut.Find("input").GetAttribute("value").ShouldBe("5");
    }

    [Fact(DisplayName = "Renders with null value shows empty")]
    public void Renders_WithNullValue_ShowsEmpty()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, null));

        cut.Find("input").GetAttribute("value").ShouldBe("");
    }

    [Fact(DisplayName = "Increment increases value by step")]
    public async Task Increment_IncreasesValue_ByStep()
    {
        int? value = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new());

        value.ShouldBe(6);
    }

    [Fact(DisplayName = "Decrement decreases value by step")]
    public async Task Decrement_DecreasesValue_ByStep()
    {
        int? value = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-down").ClickAsync(new());

        value.ShouldBe(4);
    }

    [Fact(DisplayName = "Increment respects max bound")]
    public async Task Increment_RespectsMaxBound()
    {
        int? value = 10;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Max, 10)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new());

        value.ShouldBe(10);
    }

    [Fact(DisplayName = "Decrement respects min bound")]
    public async Task Decrement_RespectsMinBound()
    {
        int? value = 0;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Min, 0)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-down").ClickAsync(new());

        value.ShouldBe(0);
    }

    [Fact(DisplayName = "Custom step value is used")]
    public async Task CustomStep_IsUsed()
    {
        decimal? value = 1.0m;
        var cut = Render<MtNumericField<decimal>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Step, 0.5m)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (decimal? v) => value = v)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new());

        value.ShouldBe(1.5m);
    }

    [Fact(DisplayName = "Increment from null starts at min when min is set")]
    public async Task Increment_FromNull_StartsAtMin_WhenMinSet()
    {
        int? value = null;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Min, 3)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new());

        value.ShouldBe(3);
    }

    [Fact(DisplayName = "Increment from null starts at default when no min")]
    public async Task Increment_FromNull_StartsAtDefault_WhenNoMin()
    {
        int? value = null;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new());

        value.ShouldBe(1);
    }

    [Fact(DisplayName = "Text input parses valid number")]
    public async Task TextInput_ParsesValidNumber()
    {
        int? value = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find("input").InputAsync(new() { Value = "42" });

        value.ShouldBe(42);
    }

    [Fact(DisplayName = "Text input clamps to max")]
    public async Task TextInput_ClampsToMax()
    {
        int? value = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Max, 10)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find("input").InputAsync(new() { Value = "999" });

        value.ShouldBe(10);
    }

    [Fact(DisplayName = "Typing toward a value above Min keeps the digits typed so far, and leaving shows the clamped value")]
    public async Task TypingBelowMin_KeepsDigitsUntilBlur()
    {
        var sent = new List<int?>();
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Min, 10)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int?>(this, sent.Add)));

        await cut.Find("input").InputAsync(new() { Value = "1" });
        cut.Find("input").GetAttribute("value").ShouldBe("1");
        await cut.Find("input").InputAsync(new() { Value = "15" });
        await cut.Find("input").InputAsync(new() { Value = "1" });
        await cut.Find("input").BlurAsync(new FocusEventArgs());

        sent.ShouldBe([10, 15, 10]);
        cut.Find("input").GetAttribute("value").ShouldBe("10");
    }

    [Fact(DisplayName = "Invalid text input does not change value")]
    public async Task InvalidTextInput_DoesNotChangeValue()
    {
        int? value = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create(this, (int? v) => value = v)));

        await cut.Find("input").InputAsync(new() { Value = "abc" });

        value.ShouldBe(5);
    }

    [Fact(DisplayName = "ArrowUp key increments value")]
    public async Task ArrowUpKeyIncrementsValue()
    {
        int? result = null;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int?>(this, v => result = v)));

        var input = cut.Find("input");
        await cut.InvokeAsync(() => input.KeyDown(new KeyboardEventArgs { Key = "ArrowUp" }));

        result.ShouldBe(6);
    }

    [Fact(DisplayName = "ArrowDown key decrements value")]
    public async Task ArrowDownKeyDecrementsValue()
    {
        int? result = null;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int?>(this, v => result = v)));

        var input = cut.Find("input");
        await cut.InvokeAsync(() => input.KeyDown(new KeyboardEventArgs { Key = "ArrowDown" }));

        result.ShouldBe(4);
    }

    [Fact(DisplayName = "Clear button resets value to null")]
    public async Task ClearButtonResetsValueToNull()
    {
        int? result = 5;
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.Clearable, true)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int?>(this, v => result = v)));

        var clearButton = cut.Find(".mt-nf-clear");
        await cut.InvokeAsync(() => clearButton.Click());

        result.ShouldBeNull();
    }

    [Fact(DisplayName = "Renders spinner buttons")]
    public void RendersSpinnerButtons()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 0));

        cut.FindAll(".mt-nf-spinner-up").Count.ShouldBe(1);
        cut.FindAll(".mt-nf-spinner-down").Count.ShouldBe(1);
    }

    [Fact(DisplayName = "Renders label with fieldset")]
    public void RendersLabelWithFieldset()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Label, "Amount"));

        cut.Find(".mt-nf-label").TextContent.ShouldBe("Amount");
        cut.FindAll(".mt-nf-fieldset").Count.ShouldBe(1);
        cut.Find(".mt-numeric-field").ClassList.ShouldContain("mt-nf-has-label");
    }

    [Fact(DisplayName = "Applies focused class on focus")]
    public void AppliesFocusedClassOnFocus()
    {
        var cut = Render<MtNumericField<int>>();

        var input = cut.Find("input");
        input.Focus();

        cut.Find(".mt-numeric-field").ClassList.ShouldContain("mt-nf-focused");
    }

    [Fact(DisplayName = "Applies error state class")]
    public void AppliesErrorStateClass()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Error, true)
            .Add(p => p.ErrorText, "Required"));

        cut.Find(".mt-numeric-field").ClassList.ShouldContain("mt-nf-error-state");
        cut.Find(".mt-nf-error").TextContent.ShouldBe("Required");
    }

    [Fact(DisplayName = "Applies disabled class and disables inputs")]
    public void AppliesDisabledClass()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Disabled, true));

        cut.Find(".mt-numeric-field").ClassList.ShouldContain("mt-nf-disabled");
        cut.Find("input").HasAttribute("disabled").ShouldBeTrue();
    }

    [Fact(DisplayName = "Renders start adornment")]
    public void RendersStartAdornment()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Adornment, Adornment.Start)
            .Add(p => p.AdornmentIcon, MythetechFrameworkIcons.Round("attach_money")));

        cut.FindAll(".mt-nf-adornment-start").Count.ShouldBe(1);
    }

    [Fact(DisplayName = "Renders clear button when clearable and has value")]
    public void RendersClearButton()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.Clearable, true));

        cut.FindAll(".mt-nf-clear").Count.ShouldBe(1);
    }

    [Fact(DisplayName = "An empty clearable field keeps the clear button's place, hidden")]
    public void EmptyClearable_HidesClearButtonInPlace()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Clearable, true));

        var clear = cut.Find(".mt-nf-clear");
        clear.ClassList.ShouldContain("mt-nf-clear-hidden");
        clear.GetAttribute("aria-hidden").ShouldBe("true");
    }

    [Theory(DisplayName = "A read-only or disabled field keeps the clear button's place, hidden and unusable")]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ReadOnlyOrDisabled_HidesClearButtonInPlace(bool readOnly, bool disabled)
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.Clearable, true)
            .Add(p => p.ReadOnly, readOnly)
            .Add(p => p.Disabled, disabled));

        var clear = cut.Find(".mt-nf-clear");
        clear.ClassList.ShouldContain("mt-nf-clear-hidden");
        clear.HasAttribute("disabled").ShouldBeTrue();
    }

    [Fact(DisplayName = "The clear button is named Clear")]
    public void ClearButton_IsNamed()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Value, 5)
            .Add(p => p.Clearable, true));

        cut.Find(".mt-nf-clear").GetAttribute("aria-label").ShouldBe("Clear");
    }

    [Fact(DisplayName = "The label names the input")]
    public void Label_NamesInput()
    {
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.Label, "Amount"));

        var id = cut.Find("input").GetAttribute("id");
        id.ShouldNotBeNullOrEmpty();
        cut.Find(".mt-nf-label").GetAttribute("for").ShouldBe(id);
    }

    [Fact(DisplayName = "Typing a decimal point keeps it when the parent echoes the value")]
    public async Task DecimalPoint_SurvivesParentEcho()
    {
        var cut = RenderEchoField(0m);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "1." });
        cut.Render(parameters => parameters.Add(p => p.Value, 1m));

        cut.Find("input").GetAttribute("value").ShouldBe("1.");
    }

    [Fact(DisplayName = "A parent render that repeats the old Value keeps the text the user typed")]
    public async Task ParentRender_WithUnchangedValue_KeepsTypedText()
    {
        var cut = RenderEchoField(1m);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "12" });
        cut.Render(parameters => parameters.Add(p => p.Value, 1m));

        cut.Find("input").GetAttribute("value").ShouldBe("12");
    }

    [Fact(DisplayName = "An echo of an earlier keystroke keeps the later text the user typed")]
    public async Task EchoOfEarlierKeystroke_KeepsLaterText()
    {
        var cut = RenderEchoField(null);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "1" });
        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "12" });
        cut.Render(parameters => parameters.Add(p => p.Value, 1m));

        cut.Find("input").GetAttribute("value").ShouldBe("12");
    }

    [Fact(DisplayName = "A new Value from the parent replaces the text")]
    public async Task ParentRender_WithNewValue_ReplacesText()
    {
        var cut = RenderEchoField(1m);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "12" });
        cut.Render(parameters => parameters.Add(p => p.Value, 5m));

        cut.Find("input").GetAttribute("value").ShouldBe("5");
    }

    [Fact(DisplayName = "A value the field sent earlier can be set again by the parent")]
    public async Task ParentSetsEarlierSentValueAgain_ReplacesText()
    {
        var cut = RenderEchoField(null);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "7" });
        cut.Render(parameters => parameters.Add(p => p.Value, 7m));
        cut.Render(parameters => parameters.Add(p => p.Value, 3m));
        cut.Render(parameters => parameters.Add(p => p.Value, 7m));

        cut.Find("input").GetAttribute("value").ShouldBe("7");
    }

    [Fact(DisplayName = "Leaving the field shows the value in its usual form")]
    public async Task Blur_ReformatsText()
    {
        var cut = RenderEchoField(0m);

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "1." });
        await cut.Find("input").BlurAsync(new FocusEventArgs());

        cut.Find("input").GetAttribute("value").ShouldBe("1");
    }

    [Fact(DisplayName = "The spinner steps from the value the field shows when the parent only listens to ValueChanged")]
    public async Task Spinner_WithoutBoundValue_StepsFromShownValue()
    {
        var sent = new List<int?>();
        var cut = Render<MtNumericField<int>>(parameters => parameters
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int?>(this, sent.Add)));

        await cut.Find(".mt-nf-spinner-up").ClickAsync(new MouseEventArgs());
        await cut.Find(".mt-nf-spinner-up").ClickAsync(new MouseEventArgs());

        sent.ShouldBe([1, 2]);
        cut.Find("input").GetAttribute("value").ShouldBe("2");
    }

    [Fact(DisplayName = "Typing sends no text back to the browser, so a render that lags behind the keys never takes them out")]
    public async Task Typing_SendsNoTextBackToTheBrowser()
    {
        using var renderer = new BatchRecorder(Services);
        var componentId = await renderer.RenderAsync(new MtNumericField<int>(), new Dictionary<string, object?>
        {
            [nameof(MtNumericField<int>.Value)] = 1,
            [nameof(MtNumericField<int>.ValueChanged)] = EventCallback.Factory.Create<int?>(this, _ => { }),
        });

        await renderer.DispatchAsync(componentId, "oninput", "12");
        await renderer.DispatchAsync(componentId, "oninput", "123");

        renderer.SentValues.ShouldBeEmpty();
    }

    [Fact(DisplayName = "Clearing a field its parent then removes doesn't focus the removed input")]
    public async Task Clear_ParentRemovesField_DoesNotFocus()
    {
        var cut = Render<ClearRemovesFieldHost>(parameters => parameters.Add(p => p.Numeric, true));

        await cut.Find(".mt-nf-clear").ClickAsync(new MouseEventArgs());

        cut.FindAll(".mt-numeric-field").ShouldBeEmpty();
        JSInterop.Invocations.ShouldNotContain(i => i.Identifier.Contains("focus", StringComparison.OrdinalIgnoreCase));
    }

    private IRenderedComponent<MtNumericField<decimal>> RenderEchoField(decimal? value) =>
        Render<MtNumericField<decimal>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<decimal?>(this, _ => { })));
}

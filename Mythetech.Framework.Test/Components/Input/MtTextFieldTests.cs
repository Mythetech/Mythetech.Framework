using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework;
using Mythetech.Framework.Components.Input;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Input;

public class MtTextFieldTests : BunitContext
{
    public MtTextFieldTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "A parent render that repeats the old Value keeps the text the user typed")]
    public async Task ParentRender_WithUnchangedValue_KeepsTypedText()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "a")
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, _ => { })));

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "ab" });
        cut.Render(parameters => parameters.Add(p => p.Value, "a"));

        cut.Find("input").GetAttribute("value").ShouldBe("ab");
    }

    [Theory(DisplayName = "Typing sends no text back to the browser, so a render that lags behind the keys never takes them out")]
    [InlineData(1)]
    [InlineData(3)]
    public async Task Typing_SendsNoTextBackToTheBrowser(int lines)
    {
        using var renderer = new BatchRecorder();
        var componentId = await renderer.RenderAsync(new MtTextField<string>(), new Dictionary<string, object?>
        {
            [nameof(MtTextField<string>.Value)] = "a",
            [nameof(MtTextField<string>.ValueChanged)] = EventCallback.Factory.Create<string>(this, _ => { }),
            [nameof(MtTextField<string>.Lines)] = lines,
        });

        await renderer.DispatchAsync(componentId, "oninput", "ab");
        await renderer.DispatchAsync(componentId, "oninput", "abc");

        renderer.SentValues.ShouldBeEmpty();
    }

    [Fact(DisplayName = "A new Value from the parent replaces the text")]
    public async Task ParentRender_WithNewValue_ReplacesText()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "a")
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, _ => { })));

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "ab" });
        cut.Render(parameters => parameters.Add(p => p.Value, "reset"));

        cut.Find("input").GetAttribute("value").ShouldBe("reset");
    }

    [Fact(DisplayName = "A value the field sent earlier can be set again by the parent")]
    public async Task ParentSetsEarlierSentValueAgain_ReplacesText()
    {
        var cut = RenderStringField("");

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "foo" });
        cut.Render(parameters => parameters.Add(p => p.Value, "foo"));
        cut.Render(parameters => parameters.Add(p => p.Value, "bar"));
        cut.Render(parameters => parameters.Add(p => p.Value, "foo"));

        cut.Find("input").GetAttribute("value").ShouldBe("foo");
    }

    [Fact(DisplayName = "An echo of an earlier keystroke keeps the later text the user typed")]
    public async Task EchoOfEarlierKeystroke_KeepsLaterText()
    {
        var cut = RenderStringField("");

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "a" });
        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "ab" });
        cut.Render(parameters => parameters.Add(p => p.Value, "a"));

        cut.Find("input").GetAttribute("value").ShouldBe("ab");
    }

    [Fact(DisplayName = "Without Immediate, an edit committed and then left sends its value once")]
    public async Task NotImmediate_CommittedEdit_SendsOnce()
    {
        var sent = new List<string>();
        var cut = RenderStringField("", sent, immediate: false);

        await cut.Find("input").FocusAsync(new FocusEventArgs());
        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "x" });
        await cut.Find("input").ChangeAsync(new ChangeEventArgs { Value = "x" });
        await cut.Find("input").BlurAsync(new FocusEventArgs());

        sent.ShouldBe(["x"]);
    }

    [Fact(DisplayName = "Without Immediate, leaving the field without an edit sends nothing")]
    public async Task NotImmediate_BlurWithoutEdit_SendsNothing()
    {
        var sent = new List<string>();
        var cut = RenderStringField("kept", sent, immediate: false);

        await cut.Find("input").FocusAsync(new FocusEventArgs());
        await cut.Find("input").BlurAsync(new FocusEventArgs());

        sent.ShouldBeEmpty();
    }

    [Fact(DisplayName = "Text an int can't hold is ignored instead of throwing")]
    public async Task IntField_Overflow_IsIgnored()
    {
        var sent = new List<int>();
        var cut = Render<MtTextField<int>>(parameters => parameters
            .Add(p => p.Value, 1)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int>(this, sent.Add)));

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "99999999999" });

        sent.ShouldBeEmpty();
    }

    [Theory(DisplayName = "A read-only or disabled field keeps the clear button's place, hidden and unusable")]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ReadOnlyOrDisabled_HidesClearButtonInPlace(bool readOnly, bool disabled)
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "x")
            .Add(p => p.Clearable, true)
            .Add(p => p.ReadOnly, readOnly)
            .Add(p => p.Disabled, disabled));

        var clear = cut.Find(".mt-tf-clear");
        clear.ClassList.ShouldContain("mt-tf-clear-hidden");
        clear.GetAttribute("aria-hidden").ShouldBe("true");
        clear.HasAttribute("disabled").ShouldBeTrue();
    }

    [Fact(DisplayName = "A T the field can't convert to fails loudly instead of never sending")]
    public async Task UnsupportedType_FailsLoudly()
    {
        var cut = Render<MtTextField<Guid>>(parameters => parameters
            .Add(p => p.Value, Guid.Empty)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<Guid>(this, _ => { })));

        await Should.ThrowAsync<InvalidCastException>(async () =>
            await cut.Find("input").InputAsync(new ChangeEventArgs { Value = Guid.NewGuid().ToString() }));
    }

    [Fact(DisplayName = "An empty clearable field keeps the clear button's place, hidden")]
    public void EmptyClearableField_ReservesClearButton()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "")
            .Add(p => p.Clearable, true));

        cut.Find(".mt-tf-clear").ClassList.ShouldContain("mt-tf-clear-hidden");
        cut.Find(".mt-tf-clear").GetAttribute("aria-hidden").ShouldBe("true");
    }

    [Fact(DisplayName = "The clear button shows and is named once the field has text")]
    public void ClearableFieldWithText_ShowsNamedClearButton()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "x")
            .Add(p => p.Clearable, true));

        cut.Find(".mt-tf-clear").ClassList.ShouldNotContain("mt-tf-clear-hidden");
        cut.Find(".mt-tf-clear").GetAttribute("aria-label").ShouldBe("Clear");
    }

    [Fact(DisplayName = "The label names the input")]
    public void Label_IsTiedToInput()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "")
            .Add(p => p.Label, "Name"));

        var id = cut.Find("input").GetAttribute("id");
        id.ShouldNotBeNullOrWhiteSpace();
        cut.Find("label").GetAttribute("for").ShouldBe(id);
    }

    [Fact(DisplayName = "The label uses an id the caller gives the input")]
    public void Label_UsesCallersId()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, "")
            .Add(p => p.Label, "Name")
            .AddUnmatched("id", "my-input"));

        cut.Find("input").GetAttribute("id").ShouldBe("my-input");
        cut.Find("label").GetAttribute("for").ShouldBe("my-input");
    }

    [Fact(DisplayName = "Clearing a field its parent then removes doesn't focus the removed input")]
    public async Task Clear_ParentRemovesField_DoesNotFocus()
    {
        var cut = Render<ClearRemovesFieldHost>();

        await cut.Find(".mt-tf-clear").ClickAsync(new MouseEventArgs());

        cut.FindAll(".mt-text-field").ShouldBeEmpty();
        JSInterop.Invocations.ShouldNotContain(i => i.Identifier.Contains("focus", StringComparison.OrdinalIgnoreCase));
    }

    [Fact(DisplayName = "A number input reads the browser's decimal point in any culture")]
    public async Task NumberInput_ParsesInvariant()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            var sent = new List<decimal>();
            var cut = Render<MtTextField<decimal>>(parameters => parameters
                .Add(p => p.InputType, InputType.Number)
                .Add(p => p.ValueChanged, EventCallback.Factory.Create<decimal>(this, sent.Add)));

            await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "1.5" });

            sent.ShouldBe([1.5m]);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact(DisplayName = "A number input writes its value with a decimal point in any culture")]
    public void NumberInput_FormatsInvariant()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            var cut = Render<MtTextField<decimal>>(parameters => parameters
                .Add(p => p.InputType, InputType.Number)
                .Add(p => p.Value, 1.5m));

            cut.Find("input").GetAttribute("value").ShouldBe("1.5");
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact(DisplayName = "The adornment button takes a name")]
    public void AdornmentButton_IsNamed()
    {
        var cut = Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Adornment, Adornment.End)
            .Add(p => p.AdornmentIcon, MythetechFrameworkIcons.Visibility)
            .Add(p => p.AdornmentAriaLabel, "Show Password"));

        cut.Find(".mt-tf-adornment-end").GetAttribute("aria-label").ShouldBe("Show Password");
    }

    private IRenderedComponent<MtTextField<string>> RenderStringField(string value, List<string>? sent = null, bool immediate = true)
        => Render<MtTextField<string>>(parameters => parameters
            .Add(p => p.Value, value)
            .Add(p => p.Immediate, immediate)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => sent?.Add(v))));

    [Fact(DisplayName = "The parent echoing the value the field sent keeps the text as typed")]
    public async Task ParentEchoesSentValue_KeepsTextAsTyped()
    {
        var cut = Render<MtTextField<double>>(parameters => parameters
            .Add(p => p.Value, 0d)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<double>(this, _ => { })));

        await cut.Find("input").InputAsync(new ChangeEventArgs { Value = "1." });
        cut.Render(parameters => parameters.Add(p => p.Value, 1d));

        cut.Find("input").GetAttribute("value").ShouldBe("1.");
    }
}

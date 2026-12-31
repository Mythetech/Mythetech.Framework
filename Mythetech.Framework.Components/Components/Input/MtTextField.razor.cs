using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace Mythetech.Framework.Components.Input;

/// <summary>
/// A compact, styled text field component with support for adornments, labels, validation, and multiline input.
/// </summary>
public partial class MtTextField<T>
{
    private ElementReference _elementRef;
    private string _text = "";
    private bool _focused;
    private bool _disposed;
    private const int MaxPendingEchoes = 64;

    private T? _parameterValue;
    private bool _hasParameterValue;
    private readonly List<T?> _pendingEchoes = new();
    private string _committedText = "";
    private readonly string _generatedId = Identifier.Create("mt-tf-");

    /// <summary>The current value of the text field.</summary>
    [Parameter] public T? Value { get; set; }

    /// <summary>Callback fired when the value changes.</summary>
    [Parameter] public EventCallback<T> ValueChanged { get; set; }

    /// <summary>Placeholder text shown when the field is empty.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Floating label displayed on the field border.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Position of the adornment icon (Start, End, or None).</summary>
    [Parameter] public Adornment Adornment { get; set; } = Adornment.None;

    /// <summary>Icon string for the adornment.</summary>
    [Parameter] public string? AdornmentIcon { get; set; }

    /// <summary>Color of the adornment icon.</summary>
    [Parameter] public Color AdornmentColor { get; set; } = Color.Default;

    /// <summary>Callback fired when the adornment icon is clicked.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnAdornmentClick { get; set; }

    /// <summary>The accessible name of the adornment button, such as "Show Password".</summary>
    [Parameter] public string? AdornmentAriaLabel { get; set; }

    /// <summary>Content rendered inside the field's frame, after the start adornment and before the input.</summary>
    [Parameter] public RenderFragment? StartContent { get; set; }

    /// <summary>Content rendered inside the field's frame, after the clear button and before the end adornment.</summary>
    [Parameter] public RenderFragment? EndContent { get; set; }

    /// <summary>When true, value updates fire on every keystroke. When false, updates fire on blur/change.</summary>
    [Parameter] public bool Immediate { get; set; } = true;

    /// <summary>Callback fired on key down events.</summary>
    [Parameter] public EventCallback<KeyboardEventArgs> OnKeyDown { get; set; }

    /// <summary>Callback fired when the field loses focus.</summary>
    [Parameter] public EventCallback<FocusEventArgs> OnBlur { get; set; }

    /// <summary>Additional CSS class(es) applied to the root element.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Inline style applied to the root element.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>When true, displays the field in an error state.</summary>
    [Parameter] public bool Error { get; set; }

    /// <summary>Error message displayed below the field when in error state.</summary>
    [Parameter] public string? ErrorText { get; set; }

    /// <summary>
    /// Number of visible text lines. Values greater than 1 render a textarea, which will be taller than the compact single-line style.
    /// </summary>
    [Parameter] public int Lines { get; set; } = 1;

    /// <summary>When true, the field is disabled and non-interactive.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>When true, the field is read-only.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>When true, a clear button appears when the field has a value.</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>When true, the field receives focus on first render.</summary>
    [Parameter] public bool AutoFocus { get; set; }

    /// <summary>The HTML input type (e.g. text, password, email). Ignored for multiline (Lines > 1).</summary>
    [Parameter] public InputType InputType { get; set; } = InputType.Text;

    /// <summary>Additional HTML attributes applied to the input/textarea element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? UserAttributes { get; set; }

    private int _inputSize => Placeholder?.Length ?? 20;

    // A number input's value always uses a decimal point, whatever the culture.
    private CultureInfo _culture => InputType == InputType.Number ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;

    private string _inputId => UserAttributes?.TryGetValue("id", out var id) == true && id?.ToString() is { Length: > 0 } callerId
        ? callerId
        : _generatedId;

    // Only a label needs the input's id.
    private string? _labelledInputId => string.IsNullOrEmpty(Label) ? null : _inputId;

    private string _inputTypeString => InputType switch
    {
        InputType.Password => "password",
        InputType.Email => "email",
        InputType.Number => "number",
        InputType.Telephone => "tel",
        InputType.Url => "url",
        InputType.Search => "search",
        InputType.Color => "color",
        InputType.Date => "date",
        InputType.DateTimeLocal => "datetime-local",
        InputType.Month => "month",
        InputType.Time => "time",
        InputType.Week => "week",
        InputType.Hidden => "hidden",
        _ => "text"
    };

    private string _rootClass
    {
        get
        {
            var classes = new List<string>();
            if (_focused) classes.Add("mt-tf-focused");
            if (Disabled) classes.Add("mt-tf-disabled");
            if (Error) classes.Add("mt-tf-error-state");
            if (!string.IsNullOrEmpty(Label)) classes.Add("mt-tf-has-label");
            if (Adornment == Adornment.Start) classes.Add("mt-tf-adorned-start");
            if (Adornment == Adornment.End || Clearable) classes.Add("mt-tf-adorned-end");
            if (StartContent is not null) classes.Add("mt-tf-has-start-content");
            if (EndContent is not null) classes.Add("mt-tf-has-end-content");
            return string.Join(" ", classes);
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var parentChangedValue = !_hasParameterValue || !SameValue(Value, _parameterValue);
        _parameterValue = Value;
        _hasParameterValue = true;

        // A render repeating the old value hasn't caught up with the typing.
        if (!parentChangedValue)
            return;

        // An echo of a value the field sent would take out later keys or reformat the text.
        var echo = _pendingEchoes.FindIndex(sent => SameValue(sent, Value));
        if (echo >= 0)
        {
            _pendingEchoes.RemoveRange(0, echo + 1);
            return;
        }

        _pendingEchoes.Clear();
        _text = Value is IFormattable formattable ? formattable.ToString(null, _culture) : Value?.ToString() ?? "";
        _committedText = _text;
    }

    private static bool SameValue(T? left, T? right) => EqualityComparer<T?>.Default.Equals(left, right);

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && AutoFocus)
        {
            await _elementRef.FocusAsync();
        }
    }

    // Bound with @bind, so Blazor takes the text from the browser and a render behind the typing writes none back.
    private async Task SetTextAsync(string? text)
    {
        _text = text ?? "";
        if (Immediate)
        {
            await UpdateValueAsync();
        }
    }

    private async Task OnChangeAsync(ChangeEventArgs e)
    {
        _text = e.Value?.ToString() ?? "";
        if (!Immediate)
        {
            await UpdateValueAsync();
        }
    }

    private async Task UpdateValueAsync()
    {
        if (typeof(T) == typeof(string))
        {
            await SendValueAsync((T)(object)_text);
            return;
        }

        T converted;
        try
        {
            converted = (T)Convert.ChangeType(_text, typeof(T), _culture);
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            return;
        }

        await SendValueAsync(converted);
    }

    private async Task SendValueAsync(T value)
    {
        if (_pendingEchoes.Count == MaxPendingEchoes)
            _pendingEchoes.RemoveAt(0);
        _pendingEchoes.Add(value);
        _committedText = _text;
        await ValueChanged.InvokeAsync(value);
    }

    private void OnFocusInternal()
    {
        _focused = true;
    }

    private async Task OnBlurInternal(FocusEventArgs e)
    {
        _focused = false;
        if (!Immediate && _text != _committedText)
        {
            await UpdateValueAsync();
        }
        await OnBlur.InvokeAsync(e);
    }

    private async Task HandleClearAsync()
    {
        _text = "";
        await SendValueAsync(typeof(T) == typeof(string) ? (T)(object)"" : default!);
        // The parent may have removed the field in response, and focusing a removed element throws.
        if (_disposed) return;
        await _elementRef.FocusAsync();
    }

    /// <summary>Sets focus to the input element.</summary>
    public ValueTask FocusAsync() => _elementRef.FocusAsync();

    /// <summary>Clears the field value and refocuses the input.</summary>
    public async Task ClearAsync() => await HandleClearAsync();

    /// <summary>Focuses the input element and selects its text.</summary>
    public ValueTask SelectAsync() => _elementRef.MudSelectAsync();

    /// <inheritdoc />
    public void Dispose() => _disposed = true;
}

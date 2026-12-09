using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace Mythetech.Framework.Components.Input;

/// <summary>
/// A compact numeric input with increment/decrement spinner buttons, supporting min/max bounds and custom step.
/// </summary>
public partial class MtNumericField<T> where T : struct, IComparable<T>
{
    private const int MaxPendingEchoes = 64;

    private ElementReference _elementRef;
    private string _inputText = "";
    private bool _focused;
    private bool _disposed;
    private T? _value;
    private T? _parameterValue;
    private bool _hasParameterValue;
    private readonly List<T?> _pendingEchoes = new();
    private readonly string _generatedId = Identifier.Create("mt-nf-");

    /// <summary>The current value of the field.</summary>
    [Parameter] public T? Value { get; set; }

    /// <summary>Callback fired when the value changes.</summary>
    [Parameter] public EventCallback<T?> ValueChanged { get; set; }

    /// <summary>Minimum allowed value.</summary>
    [Parameter] public T? Min { get; set; }

    /// <summary>Maximum allowed value.</summary>
    [Parameter] public T? Max { get; set; }

    /// <summary>Amount to increment or decrement per step. Defaults to 1.</summary>
    [Parameter] public T? Step { get; set; }

    /// <summary>Floating label displayed on the field border.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Placeholder text shown when the field is empty.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Position of the adornment icon (Start, End, or None).</summary>
    [Parameter] public Adornment Adornment { get; set; } = Adornment.None;

    /// <summary>Icon string for the adornment.</summary>
    [Parameter] public string? AdornmentIcon { get; set; }

    /// <summary>Color of the adornment icon.</summary>
    [Parameter] public Color AdornmentColor { get; set; } = Color.Default;

    /// <summary>Callback fired when the adornment icon is clicked.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnAdornmentClick { get; set; }

    /// <summary>When true, displays the field in an error state.</summary>
    [Parameter] public bool Error { get; set; }

    /// <summary>Error message displayed below the field when in error state.</summary>
    [Parameter] public string? ErrorText { get; set; }

    /// <summary>When true, the field is disabled and non-interactive.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>When true, the field is read-only.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>When true, a clear button appears when the field has a value.</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>When true, the field receives focus on first render.</summary>
    [Parameter] public bool AutoFocus { get; set; }

    /// <summary>When true, value updates fire on every keystroke. When false, updates fire on blur/change.</summary>
    [Parameter] public bool Immediate { get; set; } = true;

    /// <summary>Callback fired when the field loses focus.</summary>
    [Parameter] public EventCallback<FocusEventArgs> OnBlur { get; set; }

    /// <summary>Callback fired on key down events.</summary>
    [Parameter] public EventCallback<KeyboardEventArgs> OnKeyDown { get; set; }

    /// <summary>Additional CSS class(es) applied to the root element.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Inline style applied to the root element.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Additional HTML attributes applied to the input element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? UserAttributes { get; set; }

    private T EffectiveStep => Step ?? (T)Convert.ChangeType(1, typeof(T));

    private bool IsAtMax => _value.HasValue && Max.HasValue && _value.Value.CompareTo(Max.Value) >= 0;

    private bool IsAtMin => _value.HasValue && Min.HasValue && _value.Value.CompareTo(Min.Value) <= 0;

    private string _inputId => UserAttributes?.TryGetValue("id", out var id) == true && id?.ToString() is { Length: > 0 } callerId
        ? callerId
        : _generatedId;

    // Only a label needs the input's id.
    private string? _labelledInputId => string.IsNullOrEmpty(Label) ? null : _inputId;

    private string _rootClass
    {
        get
        {
            var classes = new List<string>();
            if (_focused) classes.Add("mt-nf-focused");
            if (Disabled) classes.Add("mt-nf-disabled");
            if (Error) classes.Add("mt-nf-error-state");
            if (!string.IsNullOrEmpty(Label)) classes.Add("mt-nf-has-label");
            if (Adornment == Adornment.Start) classes.Add("mt-nf-adorned-start");
            if (Adornment == Adornment.End) classes.Add("mt-nf-adorned-end");
            return string.Join(" ", classes);
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        var parentChangedValue = !_hasParameterValue || !Nullable.Equals(Value, _parameterValue);
        _parameterValue = Value;
        _hasParameterValue = true;

        // A render repeating the old value hasn't caught up with the typing.
        if (!parentChangedValue)
            return;

        // An echo of a value the field sent would take out later keys or reformat the text.
        var echo = _pendingEchoes.FindIndex(sent => Nullable.Equals(sent, Value));
        if (echo >= 0)
        {
            _pendingEchoes.RemoveRange(0, echo + 1);
            return;
        }

        _pendingEchoes.Clear();
        _value = Value;
        _inputText = Format(Value);
    }

    private static string Format(T? value) => value.HasValue ? value.Value.ToString() ?? "" : "";

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && AutoFocus)
        {
            await _elementRef.FocusAsync();
        }
    }

    private T Clamp(T value)
    {
        if (Min.HasValue && value.CompareTo(Min.Value) < 0) return Min.Value;
        if (Max.HasValue && value.CompareTo(Max.Value) > 0) return Max.Value;
        return value;
    }

    private T Add(T a, T b)
    {
        return (T)Convert.ChangeType(Convert.ToDecimal(a) + Convert.ToDecimal(b), typeof(T));
    }

    private T Subtract(T a, T b)
    {
        return (T)Convert.ChangeType(Convert.ToDecimal(a) - Convert.ToDecimal(b), typeof(T));
    }

    private async Task SetValueAsync(T? value, bool showValue)
    {
        _value = value;
        if (showValue)
            _inputText = Format(value);
        if (_pendingEchoes.Count == MaxPendingEchoes)
            _pendingEchoes.RemoveAt(0);
        _pendingEchoes.Add(value);
        await ValueChanged.InvokeAsync(value);
    }

    internal async Task IncrementAsync()
    {
        if (Disabled || ReadOnly) return;

        if (!_value.HasValue)
        {
            var initial = Min ?? Add((T)Convert.ChangeType(0, typeof(T)), EffectiveStep);
            await SetValueAsync(Clamp(initial), showValue: true);
            return;
        }

        if (IsAtMax) return;

        await SetValueAsync(Clamp(Add(_value.Value, EffectiveStep)), showValue: true);
    }

    internal async Task DecrementAsync()
    {
        if (Disabled || ReadOnly) return;
        if (!_value.HasValue) return;
        if (IsAtMin) return;

        await SetValueAsync(Clamp(Subtract(_value.Value, EffectiveStep)), showValue: true);
    }

    // Bound with @bind, so Blazor takes the text from the browser and a render behind the typing writes none back.
    private async Task SetTextAsync(string? text)
    {
        _inputText = text ?? "";
        if (Immediate)
        {
            await ParseAndUpdateAsync(_inputText);
        }
    }

    private async Task OnChangeAsync(ChangeEventArgs e)
    {
        _inputText = e.Value?.ToString() ?? "";
        if (!Immediate)
        {
            await ParseAndUpdateAsync(_inputText);
        }
    }

    private async Task ParseAndUpdateAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            await SetValueAsync(null, showValue: false);
            return;
        }

        T parsed;
        try
        {
            parsed = (T)Convert.ChangeType(text, typeof(T));
        }
        catch (Exception ex) when (ex is FormatException or OverflowException)
        {
            return;
        }

        // The text keeps what was typed, such as "1." or a first digit below Min, until the field is left.
        await SetValueAsync(Clamp(parsed), showValue: false);
    }

    private void OnFocusInternal()
    {
        _focused = true;
    }

    private async Task OnBlurInternal(FocusEventArgs e)
    {
        _focused = false;
        if (_value.HasValue)
        {
            _inputText = Format(_value);
        }
        await OnBlur.InvokeAsync(e);
    }

    internal async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "ArrowUp")
        {
            await IncrementAsync();
        }
        else if (e.Key == "ArrowDown")
        {
            await DecrementAsync();
        }

        await OnKeyDown.InvokeAsync(e);
    }

    private async Task HandleClearAsync()
    {
        await SetValueAsync(null, showValue: true);
        // The parent may have removed the field in response, and focusing a removed element throws.
        if (_disposed) return;
        await _elementRef.FocusAsync();
    }

    /// <summary>Sets focus to the input element.</summary>
    public ValueTask FocusAsync() => _elementRef.FocusAsync();

    /// <summary>Clears the field value and refocuses the input.</summary>
    public async Task ClearAsync() => await HandleClearAsync();

    /// <summary>Selects the input element (focuses it).</summary>
    public ValueTask SelectAsync() => _elementRef.FocusAsync();

    /// <inheritdoc />
    public void Dispose() => _disposed = true;
}

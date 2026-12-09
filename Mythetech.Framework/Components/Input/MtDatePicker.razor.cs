using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace Mythetech.Framework.Components.Input;

/// <summary>
/// A date field the size of <see cref="MtTextField{T}"/> and <see cref="MtSelect{T}"/> that opens a calendar to pick a day.
/// </summary>
public partial class MtDatePicker
{
    private bool _isOpen;
    private bool _focused;
    private DateTime? _value;
    private DateTime? _parameterValue;
    private bool _hasParameterValue;

    /// <summary>The selected date, or <c>null</c> when none is picked.</summary>
    [Parameter] public DateTime? Value { get; set; }

    /// <summary>Raised with the picked date, or <c>null</c> when the date is cleared.</summary>
    [Parameter] public EventCallback<DateTime?> ValueChanged { get; set; }

    /// <summary>The outlined label displayed on the border.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Text shown when no date is picked.</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>The format the date is shown in. Defaults to the current culture's short date.</summary>
    [Parameter] public string? DateFormat { get; set; }

    /// <summary>Whether a clear button is shown while a date is picked.</summary>
    [Parameter] public bool Clearable { get; set; }

    /// <summary>Whether the picker is disabled.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Whether the picker shows its date without letting it change. Unlike <see cref="Disabled"/>, it stays focusable and is not dimmed.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>The earliest day that can be picked.</summary>
    [Parameter] public DateTime? MinDate { get; set; }

    /// <summary>The latest day that can be picked.</summary>
    [Parameter] public DateTime? MaxDate { get; set; }

    /// <summary>The point on the field the calendar opens from. Use <see cref="Origin.BottomRight"/> for a picker at the right edge of the window.</summary>
    [Parameter] public Origin AnchorOrigin { get; set; } = Origin.BottomLeft;

    /// <summary>The point on the calendar that meets <see cref="AnchorOrigin"/>.</summary>
    [Parameter] public Origin TransformOrigin { get; set; } = Origin.TopLeft;

    /// <summary>Additional CSS class for the field.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>Inline style for the field.</summary>
    [Parameter] public string? Style { get; set; }

    /// <summary>Unmatched attributes to pass to the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? UserAttributes { get; set; }

    private string _rootClass
    {
        get
        {
            var classes = new List<string>();
            if (_focused || _isOpen) classes.Add("mt-dp-focused");
            if (_isOpen) classes.Add("mt-dp-open");
            if (Disabled) classes.Add("mt-dp-disabled");
            if (ReadOnly) classes.Add("mt-dp-readonly");
            if (!string.IsNullOrEmpty(Label)) classes.Add("mt-dp-has-label");
            return string.Join(" ", classes);
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        // A render repeating the old value hasn't caught up with the pick.
        if (!_hasParameterValue || Value != _parameterValue)
            _value = Value;
        _parameterValue = Value;
        _hasParameterValue = true;

        if (Disabled || ReadOnly) _isOpen = false;
    }

    private void Toggle()
    {
        if (Disabled || ReadOnly) return;
        _isOpen = !_isOpen;
    }

    private void Close() => _isOpen = false;

    private void HandleKeyDown(KeyboardEventArgs e)
    {
        switch (e.Key)
        {
            case "Enter" or " ":
                Toggle();
                break;
            case "ArrowDown" when !_isOpen:
                Toggle();
                break;
            case "Escape":
                Close();
                break;
        }
    }

    private async Task PickAsync(DateTime? date)
    {
        _isOpen = false;
        _value = date;
        await ValueChanged.InvokeAsync(date);
    }

    private async Task ClearAsync()
    {
        if (Disabled || ReadOnly) return;
        _isOpen = false;
        _value = null;
        await ValueChanged.InvokeAsync(null);
    }
}

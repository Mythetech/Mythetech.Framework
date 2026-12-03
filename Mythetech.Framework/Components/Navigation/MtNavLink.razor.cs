using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using MudBlazor;

namespace Mythetech.Framework.Components.Navigation;

/// <summary>
/// A shadcn-inspired navigation link that highlights based on the current route.
/// Supports both expanded (icon + text) and collapsed (icon-only with tooltip) modes.
/// </summary>
public partial class MtNavLink : MudComponentBase, IDisposable
{
    private const string AriaLabel = "aria-label";

    private string? _hrefAbsolute;
    private Dictionary<string, object?> _attributes = new();

    [Inject]
    private NavigationManager NavigationManager { get; set; } = default!;

    /// <summary>
    /// The URL this link navigates to.
    /// </summary>
    [Parameter, EditorRequired]
    public string Href { get; set; } = "";

    /// <summary>
    /// The icon displayed in the link.
    /// </summary>
    [Parameter, EditorRequired]
    public string Icon { get; set; } = "";

    /// <summary>
    /// The text label displayed next to the icon.
    /// </summary>
    [Parameter, EditorRequired]
    public string Text { get; set; } = "";

    /// <summary>
    /// How the link URL is matched against the current location to determine active state.
    /// Defaults to <see cref="NavLinkMatch.Prefix"/>.
    /// </summary>
    [Parameter]
    public NavLinkMatch Match { get; set; } = NavLinkMatch.Prefix;

    /// <summary>
    /// When true, renders a compact icon-only link with a tooltip showing the text.
    /// </summary>
    [Parameter]
    public bool IsCollapsed { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        NavigationManager.LocationChanged += OnLocationChanged;
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _hrefAbsolute = NavigationManager.ToAbsoluteUri(Href).AbsoluteUri;

        _attributes = new Dictionary<string, object?>(UserAttributes);

        // A collapsed link shows only its icon, so its text names it unless the caller gives it a name.
        if (IsCollapsed && !string.IsNullOrWhiteSpace(Text) && !_attributes.Keys.Any(k => string.Equals(k, AriaLabel, StringComparison.OrdinalIgnoreCase)))
            _attributes[AriaLabel] = Text;
    }

    // Matches as ASP.NET's NavLink does on .NET 10, where an exact match ignores the query string and fragment.
    private bool IsActive()
    {
        if (_hrefAbsolute == null) return false;

        var currentUri = NavigationManager.Uri;

        if (EqualsExactlyOrWithTrailingSlash(currentUri, _hrefAbsolute))
            return true;

        if (Match == NavLinkMatch.Prefix)
            return IsPrefixAtSeparator(currentUri, _hrefAbsolute);

        var currentPath = WithoutQueryAndFragment(currentUri);
        return EqualsExactlyOrWithTrailingSlash(currentPath, _hrefAbsolute)
            || EqualsExactlyOrWithTrailingSlash(currentPath, WithoutQueryAndFragment(_hrefAbsolute));
    }

    private static bool EqualsExactlyOrWithTrailingSlash(string currentUri, string hrefAbsolute)
    {
        if (string.Equals(currentUri, hrefAbsolute, StringComparison.OrdinalIgnoreCase))
            return true;

        return currentUri.Length == hrefAbsolute.Length - 1
            && hrefAbsolute[^1] == '/'
            && hrefAbsolute.StartsWith(currentUri, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsPrefixAtSeparator(string currentUri, string hrefAbsolute)
    {
        if (currentUri.Length <= hrefAbsolute.Length || !currentUri.StartsWith(hrefAbsolute, StringComparison.OrdinalIgnoreCase))
            return false;

        return hrefAbsolute.Length == 0
            || !IsUnreserved(hrefAbsolute[^1])
            || !IsUnreserved(currentUri[hrefAbsolute.Length]);
    }

    // RFC 3986 unreserved characters, which never separate the parts of a URI.
    private static bool IsUnreserved(char c) =>
        char.IsLetterOrDigit(c) || c is '-' or '.' or '_' or '~';

    private static string WithoutQueryAndFragment(string uri)
    {
        var end = uri.IndexOfAny(['?', '#']);
        return end < 0 ? uri : uri[..end];
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args)
    {
        InvokeAsync(StateHasChanged);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        NavigationManager.LocationChanged -= OnLocationChanged;
    }
}

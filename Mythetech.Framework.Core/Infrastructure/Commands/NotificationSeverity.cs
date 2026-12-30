namespace Mythetech.Framework.Infrastructure.Commands;

/// <summary>
/// How important a <see cref="ShowNotification"/> message is.
/// </summary>
public enum NotificationSeverity
{
    /// <summary>No particular severity.</summary>
    Normal,

    /// <summary>Something the user may want to know.</summary>
    Info,

    /// <summary>An action finished as intended.</summary>
    Success,

    /// <summary>Something may need the user's attention.</summary>
    Warning,

    /// <summary>An action failed.</summary>
    Error
}

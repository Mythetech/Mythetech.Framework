namespace Mythetech.Framework.Desktop.Updates;

/// <summary>
/// Lets an app hold back the restart that installs an update, for example to ask about unsaved work.
/// Register one as a singleton; without one, the restart goes ahead at once.
/// </summary>
public interface IUpdateRestartGuard
{
    /// <summary>
    /// Asked when the user chooses to restart. Return false to keep the app running; the update stays downloaded.
    /// </summary>
    Task<bool> CanRestartAsync();
}

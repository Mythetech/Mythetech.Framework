namespace Mythetech.Framework.Desktop.Updates;

/// <summary>
/// Abstraction for application update operations.
/// Publishes events via message bus instead of using callbacks.
/// </summary>
public interface IUpdateService
{
    /// <summary>
    /// Whether the app is running in a Velopack-managed context (vs. debug/dev).
    /// </summary>
    bool IsInstalled { get; }

    /// <summary>
    /// Current application version.
    /// </summary>
    Version? CurrentVersion { get; }

    /// <summary>
    /// The currently available update, if any.
    /// </summary>
    UpdateInfo? AvailableUpdate { get; }

    /// <summary>
    /// Checks for available updates.
    /// Publishes UpdateCheckStarted, UpdateCheckCompleted, and UpdateAvailable events.
    /// On failure, publishes UpdateCheckFailed.
    /// </summary>
    Task CheckForUpdatesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks for updates if the app is installed and AutoCheckOnStartup is enabled.
    /// Call from your layout's OnAfterRenderAsync for non-blocking startup checks.
    /// </summary>
    Task CheckForUpdatesOnStartupAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the available update.
    /// Publishes UpdateDownloadStarted, UpdateDownloadProgress, and UpdateDownloadCompleted events.
    /// </summary>
    Task DownloadUpdateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies downloaded update and restarts the application, without asking the <see cref="IUpdateRestartGuard"/>.
    /// </summary>
    void ApplyUpdateAndRestart();

    /// <summary>
    /// Asks the <see cref="IUpdateRestartGuard"/>, if the app registered one, then applies the downloaded update and
    /// restarts the application. Returns false when the guard kept the app running.
    /// </summary>
    Task<bool> TryApplyUpdateAndRestartAsync()
    {
        ApplyUpdateAndRestart();
        return Task.FromResult(true);
    }

    /// <summary>
    /// Applies downloaded update on next application exit (no immediate restart).
    /// </summary>
    void ApplyUpdateOnExit();
}

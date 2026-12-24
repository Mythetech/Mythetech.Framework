using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mythetech.Framework.Desktop.Updates.Events;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Infrastructure.Settings;
using Mythetech.Framework.Infrastructure.Smoke;
using Velopack;

namespace Mythetech.Framework.Desktop.Updates;

/// <summary>
/// Velopack-based implementation of the update service.
/// Publishes events via message bus for UI components to consume.
/// </summary>
public class VelopackUpdateService : IUpdateService
{
    private readonly UpdateServiceOptions _options;
    private readonly IMessageBus _messageBus;
    private readonly ISettingsProvider? _settingsProvider;
    private readonly ILogger<VelopackUpdateService> _logger;
    private readonly ISmokeTestContext? _smokeTestContext;
    private readonly IUpdateRestartGuard? _restartGuard;
    private UpdateManager? _updateManager;

    public VelopackUpdateService(
        IOptions<UpdateServiceOptions> options,
        IMessageBus messageBus,
        ILogger<VelopackUpdateService> logger,
        ISettingsProvider? settingsProvider = null,
        ISmokeTestContext? smokeTestContext = null,
        IUpdateRestartGuard? restartGuard = null)
    {
        _options = options.Value;
        _messageBus = messageBus;
        _logger = logger;
        _settingsProvider = settingsProvider;
        _smokeTestContext = smokeTestContext;
        _restartGuard = restartGuard;
    }

    /// <inheritdoc />
    public bool IsInstalled => GetUpdateManagerSafe()?.IsInstalled ?? false;

    /// <inheritdoc />
    public Version? CurrentVersion
    {
        get
        {
            var semVer = GetUpdateManagerSafe()?.CurrentVersion;
            if (semVer is null) return null;
            return new Version(semVer.Major, semVer.Minor, semVer.Patch);
        }
    }

    /// <inheritdoc />
    public UpdateInfo? AvailableUpdate { get; private set; }

    private UpdateManager? GetUpdateManagerSafe()
    {
        try
        {
            return GetUpdateManager();
        }
        catch
        {
            return null;
        }
    }

    private UpdateManager GetUpdateManager()
    {
        if (_updateManager is not null)
            return _updateManager;

        if (string.IsNullOrEmpty(_options.UpdateUrl))
            throw new InvalidOperationException("Update URL not configured. Call AddUpdateService with a valid URL.");

        var options = new UpdateOptions
        {
            AllowVersionDowngrade = _options.AllowDowngrade,
            ExplicitChannel = _options.Channel
        };

        _updateManager = new UpdateManager(_options.UpdateUrl, options);

        return _updateManager;
    }

    /// <inheritdoc />
    public async Task CheckForUpdatesAsync(CancellationToken cancellationToken = default)
    {
        var manager = GetUpdateManagerSafe();
        if (manager is null || !manager.IsInstalled)
        {
            _logger.LogDebug("Update check skipped - app is not installed via Velopack");
            await _messageBus.PublishAsync(new UpdateCheckCompleted(null));
            return;
        }

        await _messageBus.PublishAsync(new UpdateCheckStarted());

        try
        {
            // Velopack reads the packages directory synchronously before its first await, and callers are often on the UI thread.
            var update = await Task.Run(() => manager.CheckForUpdatesAsync());

            if (update is null)
            {
                _logger.LogDebug("No updates available");
                AvailableUpdate = null;
                await _messageBus.PublishAsync(new UpdateCheckCompleted(null));
                return;
            }

            var semVer = update.TargetFullRelease.Version;
            var updateInfo = new UpdateInfo
            {
                TargetVersion = new Version(semVer.Major, semVer.Minor, semVer.Patch),
                Size = update.TargetFullRelease.Size,
                ReleaseNotes = update.TargetFullRelease.NotesMarkdown,
                VelopackUpdate = update
            };

            AvailableUpdate = updateInfo;
            _logger.LogInformation("Update available: {Version}", updateInfo.TargetVersion);

            await _messageBus.PublishAsync(new UpdateCheckCompleted(updateInfo));
            await _messageBus.PublishAsync(new UpdateAvailable(updateInfo));

            var settings = _settingsProvider?.GetSettings<UpdateSettings>();
            if (settings?.AutoDownload == true)
            {
                _logger.LogInformation("Auto-downloading update per settings");
                await DownloadUpdateAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check for updates");
            await _messageBus.PublishAsync(new UpdateCheckFailed(ex));
            await _messageBus.PublishAsync(new UpdateCheckCompleted(null));
        }
    }

    /// <inheritdoc />
    public async Task CheckForUpdatesOnStartupAsync(CancellationToken cancellationToken = default)
    {
        if (_smokeTestContext?.IsEnabled == true)
        {
            _logger.LogDebug("Startup update check skipped - smoke run");
            return;
        }

        if (!IsInstalled)
        {
            _logger.LogDebug("Startup update check skipped - app is not installed via Velopack");
            return;
        }

        var settings = _settingsProvider?.GetSettings<UpdateSettings>();
        if (settings?.AutoCheckOnStartup != true)
        {
            _logger.LogDebug("Startup update check skipped - disabled in settings");
            return;
        }

        await CheckForUpdatesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DownloadUpdateAsync(CancellationToken cancellationToken = default)
    {
        if (AvailableUpdate is null)
            throw new InvalidOperationException("No update available to download. Call CheckForUpdatesAsync first.");

        if (AvailableUpdate.VelopackUpdate is not Velopack.UpdateInfo veloUpdate)
            throw new InvalidOperationException("Invalid update state.");

        await _messageBus.PublishAsync(new UpdateDownloadStarted(AvailableUpdate));

        var progress = new UpdateProgressRelay(_messageBus, AvailableUpdate);
        try
        {
            try
            {
                await GetUpdateManager().DownloadUpdatesAsync(veloUpdate, progress.Report);
            }
            finally
            {
                await progress.CompleteAsync();
            }

            AvailableUpdate.IsDownloaded = true;
            _logger.LogInformation("Update downloaded: {Version}", AvailableUpdate.TargetVersion);

            await _messageBus.PublishAsync(new UpdateDownloadCompleted(AvailableUpdate));
            await _messageBus.PublishAsync(new UpdateReadyToInstall(AvailableUpdate));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download update");
            await _messageBus.PublishAsync(new UpdateDownloadFailed(AvailableUpdate, ex));
        }
    }

    /// <inheritdoc />
    public void ApplyUpdateAndRestart()
    {
        if (AvailableUpdate?.VelopackUpdate is not Velopack.UpdateInfo veloUpdate)
            throw new InvalidOperationException("No downloaded update available to apply.");

        if (!AvailableUpdate.IsDownloaded)
            throw new InvalidOperationException("Update has not been downloaded yet.");

        _logger.LogInformation("Applying update and restarting: {Version}", AvailableUpdate.TargetVersion);
        GetUpdateManager().ApplyUpdatesAndRestart(veloUpdate);
    }

    /// <inheritdoc />
    public async Task<bool> TryApplyUpdateAndRestartAsync()
    {
        try
        {
            if (_restartGuard is not null && !await _restartGuard.CanRestartAsync())
                return false;
        }
        catch (Exception ex)
        {
            // Nobody answered for the unsaved work, and the update can still be installed later.
            _logger.LogError(ex, "Asking whether to restart for an update failed, so the app keeps running");
            return false;
        }

        ApplyUpdateAndRestart();
        return true;
    }

    /// <inheritdoc />
    public void ApplyUpdateOnExit()
    {
        if (AvailableUpdate?.VelopackUpdate is not Velopack.UpdateInfo veloUpdate)
            throw new InvalidOperationException("No downloaded update available to apply.");

        if (!AvailableUpdate.IsDownloaded)
            throw new InvalidOperationException("Update has not been downloaded yet.");

        _logger.LogInformation("Update will be applied on exit: {Version}", AvailableUpdate.TargetVersion);
        GetUpdateManager().ApplyUpdatesAndExit(veloUpdate);
    }
}

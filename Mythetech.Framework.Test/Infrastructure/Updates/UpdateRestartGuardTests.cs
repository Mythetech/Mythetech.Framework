using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MudBlazor.Services;
using Mythetech.Framework.Desktop.Updates;
using Mythetech.Framework.Desktop.Updates.Components;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Test.Utilities;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Updates;

public class UpdateRestartGuardTests : BunitContext
{
    private readonly IUpdateRestartGuard _guard = Substitute.For<IUpdateRestartGuard>();
    private readonly RecordingLogger<VelopackUpdateService> _logger = new();

    [Fact(DisplayName = "A refused restart leaves the app running")]
    public async Task Refused_DoesNotRestart()
    {
        _guard.CanRestartAsync().Returns(false);

        (await Service().TryApplyUpdateAndRestartAsync()).ShouldBeFalse();
    }

    // With no update downloaded, going ahead is what throws.
    [Fact(DisplayName = "An allowed restart goes ahead")]
    public async Task Allowed_Restarts()
    {
        _guard.CanRestartAsync().Returns(true);

        await Should.ThrowAsync<InvalidOperationException>(() => Service().TryApplyUpdateAndRestartAsync());
    }

    [Fact(DisplayName = "A guard that fails keeps the app running and is logged")]
    public async Task Failing_DoesNotRestart()
    {
        _guard.CanRestartAsync().ThrowsAsync(new IOException("no answer"));

        (await Service().TryApplyUpdateAndRestartAsync()).ShouldBeFalse();
        _logger.Entries.ShouldContain(e => e.Level == LogLevel.Error);
    }

    [Fact(DisplayName = "The update banner asks before it restarts")]
    public async Task Banner_Asks()
    {
        var updates = DownloadedUpdate();
        var cut = Render<UpdateNotificationBanner>();

        await cut.Find("button:contains('Restart to Update')").ClickAsync(new());

        await updates.Received(1).TryApplyUpdateAndRestartAsync();
        updates.DidNotReceive().ApplyUpdateAndRestart();
    }

    [Fact(DisplayName = "The update dialog asks before it restarts")]
    public async Task Dialog_Asks()
    {
        var updates = DownloadedUpdate();
        var provider = Render<MudBlazor.MudDialogProvider>();
        await provider.InvokeAsync(() => Services.GetRequiredService<MudBlazor.IDialogService>().ShowAsync<UpdateProgressDialog>());

        await provider.Find("button:contains('Restart Now')").ClickAsync(new());

        await updates.Received(1).TryApplyUpdateAndRestartAsync();
        updates.DidNotReceive().ApplyUpdateAndRestart();
    }

    [Fact(DisplayName = "The update settings ask before they restart, and can ask again after a refusal")]
    public async Task Settings_AsksEachTime()
    {
        var updates = DownloadedUpdate();
        updates.TryApplyUpdateAndRestartAsync().Returns(false);
        var cut = Render<UpdateSettingsEndingContent>();

        await cut.Find("button:contains('Restart to Update')").ClickAsync(new());
        await cut.Find("button:contains('Restart to Update')").ClickAsync(new());

        await updates.Received(2).TryApplyUpdateAndRestartAsync();
        updates.DidNotReceive().ApplyUpdateAndRestart();
    }

    private VelopackUpdateService Service() => new(
        Options.Create(new UpdateServiceOptions { UpdateUrl = "https://updates.example.invalid" }),
        Substitute.For<IMessageBus>(),
        _logger,
        restartGuard: _guard);

    private IUpdateService DownloadedUpdate()
    {
        var updates = Substitute.For<IUpdateService>();
        updates.AvailableUpdate.Returns(new UpdateInfo { TargetVersion = new Version(2, 0, 0), IsDownloaded = true });
        Services.AddMudServices();
        Services.AddSingleton(updates);
        Services.AddSingleton(Substitute.For<IMessageBus>());
        JSInterop.Mode = JSRuntimeMode.Loose;
        return updates;
    }
}

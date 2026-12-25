using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework.Desktop.Updates;
using Mythetech.Framework.Desktop.Updates.Components;
using Mythetech.Framework.Desktop.Updates.Events;
using Mythetech.Framework.Infrastructure.MessageBus;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Updates;

/// <summary>
/// The update service reports a failure with an event and doesn't throw, so the components have to listen for it.
/// </summary>
public class UpdateFailureTests : BunitContext
{
    private static readonly UpdateInfo Update = new() { TargetVersion = new Version(2, 0, 0) };

    private readonly IUpdateService _updates = Substitute.For<IUpdateService>();
    private readonly IMessageBus _bus = Substitute.For<IMessageBus>();

    public UpdateFailureTests()
    {
        _updates.IsInstalled.Returns(true);
        Services.AddMudServices();
        Services.AddSingleton(_updates);
        Services.AddSingleton(_bus);
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "A failed download offers a retry in the update banner")]
    public async Task Banner_DownloadFails_OffersRetry()
    {
        _updates.AvailableUpdate.Returns(Update);
        var cut = Render<UpdateNotificationBanner>();
        FailDownloadsOf<UpdateNotificationBanner>(cut);

        await cut.Find("button:contains('Download')").ClickAsync(new());

        cut.FindComponents<MudProgressLinear>().ShouldBeEmpty();
        await cut.Find("button:contains('Retry')").ClickAsync(new());
        await _updates.Received(2).DownloadUpdateAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "A failed download says so and offers a retry in the update dialog")]
    public async Task Dialog_DownloadFails_SaysSoAndOffersRetry()
    {
        _updates.AvailableUpdate.Returns(Update);
        var provider = Render<MudDialogProvider>();
        await provider.InvokeAsync(() => Services.GetRequiredService<IDialogService>().ShowAsync<UpdateProgressDialog>());
        FailDownloadsOf(provider.FindComponent<UpdateProgressDialog>());

        await provider.Find("button:contains('Download')").ClickAsync(new());

        provider.FindComponents<MudProgressLinear>().ShouldBeEmpty();
        provider.FindComponent<MudAlert>().Instance.Severity.ShouldBe(Severity.Error);
        await provider.Find("button:contains('Retry')").ClickAsync(new());
        await _updates.Received(2).DownloadUpdateAsync(Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "A download that fails after it was started elsewhere shows a retry in the update settings")]
    public async Task Settings_DownloadFailsElsewhere_ShowsRetry()
    {
        _updates.AvailableUpdate.Returns(Update);
        var cut = Render<UpdateSettingsEndingContent>();
        await cut.InvokeAsync(() => Consume(cut.Instance, new UpdateDownloadProgress(Update, 40)));

        await cut.InvokeAsync(() => Consume(cut.Instance, new UpdateDownloadFailed(Update, new IOException("offline"))));

        cut.FindAll("button:contains('Retry')").Count.ShouldBe(1);
    }

    private void FailDownloadsOf<TComponent>(IRenderedComponent<TComponent> cut) where TComponent : Microsoft.AspNetCore.Components.IComponent =>
        _updates.DownloadUpdateAsync(Arg.Any<CancellationToken>()).Returns(async _ =>
        {
            await Consume(cut.Instance, new UpdateDownloadProgress(Update, 40));
            await Consume(cut.Instance, new UpdateDownloadFailed(Update, new IOException("offline")));
        });

    private static Task Consume<TMessage>(object component, TMessage message) where TMessage : class =>
        component is IConsumer<TMessage> consumer ? consumer.Consume(message) : Task.CompletedTask;
}

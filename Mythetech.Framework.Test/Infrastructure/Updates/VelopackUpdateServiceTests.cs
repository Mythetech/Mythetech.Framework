using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mythetech.Framework.Desktop.Updates;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Infrastructure.Settings;
using Mythetech.Framework.Infrastructure.Smoke;
using Mythetech.Framework.Test.Utilities;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Updates;

public class VelopackUpdateServiceTests
{
    [Fact(DisplayName = "The startup update check doesn't run on a smoke run")]
    public async Task StartupCheck_SkipsSmokeRuns()
    {
        var messageBus = Substitute.For<IMessageBus>();
        var settingsProvider = Substitute.For<ISettingsProvider>();
        var logger = new RecordingLogger<VelopackUpdateService>();
        var smoke = Substitute.For<ISmokeTestContext>();
        smoke.IsEnabled.Returns(true);
        var service = new VelopackUpdateService(
            Options.Create(new UpdateServiceOptions { UpdateUrl = "https://updates.example.invalid" }),
            messageBus,
            logger,
            settingsProvider,
            smoke);

        await service.CheckForUpdatesOnStartupAsync();

        logger.Entries.ShouldContain(e => e.Level == LogLevel.Debug && e.Message.Contains("smoke run"));
        settingsProvider.DidNotReceive().GetSettings<UpdateSettings>();
        messageBus.ReceivedCalls().ShouldBeEmpty();
    }
}

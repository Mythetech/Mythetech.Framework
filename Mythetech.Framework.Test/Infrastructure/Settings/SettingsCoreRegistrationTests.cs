using Microsoft.Extensions.DependencyInjection;
using Mythetech.Framework.Components.Settings.Editors;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Infrastructure.Privacy;
using Mythetech.Framework.Infrastructure.Settings;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Settings;

public class SettingsCoreRegistrationTests
{
    [Fact(DisplayName = "AddSettingsCore saves a changed setting without any editors registered")]
    public async Task AddSettingsCore_SavesChanges_WithoutEditors()
    {
        var storage = Substitute.For<ISettingsStorage>();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMessageBus();
        services.AddSettingsCore();
        services.AddSettingsStorage(storage);
        services.RegisterSettingsFromAssembly(typeof(PrivacySettings).Assembly);
        await using var provider = services.BuildServiceProvider();
        provider.UseMessageBus();

        await provider.GetRequiredService<ISettingsProvider>()
            .NotifySettingsChangedAsync(provider.GetRequiredService<PrivacySettings>());

        provider.GetService<ISettingsEditorRegistry>().ShouldBeNull();
        await storage.Received(1).SaveSettingsAsync(new PrivacySettings().SettingsId, Arg.Any<string>());
    }

    [Fact(DisplayName = "AddSettingsFramework adds the default editors to the core settings services")]
    public void AddSettingsFramework_AddsDefaultEditors()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMessageBus();
        services.AddSettingsFramework();
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<ISettingsProvider>().ShouldNotBeNull();
        provider.GetRequiredService<ISettingsEditorRegistry>()
            .GetEditorForType(typeof(bool)).ShouldBe(typeof(BoolSettingEditor));
    }
}

using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Mythetech.Framework.Components.Buttons;
using Mythetech.Framework.Infrastructure;
using Mythetech.Framework.Infrastructure.Mcp;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Infrastructure.Plugins;
using Mythetech.Framework.Infrastructure.Privacy;
using Mythetech.Framework.Infrastructure.Secrets;
using Mythetech.Framework.Infrastructure.Settings;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure;

public class CoreAssemblyTests
{
    private static readonly Assembly Core = typeof(IMessageBus).Assembly;
    private static readonly Assembly Framework = typeof(MtButton).Assembly;

    [Fact(DisplayName = "Core references no UI library")]
    public void Core_ReferencesNoUiLibrary()
    {
        var uiReferences = Core.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("MudBlazor") || name.StartsWith("Microsoft.AspNetCore") || name == "Microsoft.JSInterop");

        uiReferences.ShouldBeEmpty();
    }

    // Plugins and libraries built before a type moved to Core still look for it in Mythetech.Framework.
    [Theory(DisplayName = "A type that moved to Core still resolves by its Mythetech.Framework name")]
    [InlineData("Mythetech.Framework.MythetechFrameworkIcons")]
    [InlineData("Mythetech.Framework.Components.FeatureFlags.FeatureFlagStateProvider")]
    [InlineData("Mythetech.Framework.Infrastructure.ILinkOpenService")]
    [InlineData("Mythetech.Framework.Infrastructure.Environment.IRuntimeEnvironment")]
    [InlineData("Mythetech.Framework.Infrastructure.Files.IFileSaveService")]
    [InlineData("Mythetech.Framework.Infrastructure.Initialization.IAsyncInitializationHook")]
    [InlineData("Mythetech.Framework.Infrastructure.Mcp.IMcpTool")]
    [InlineData("Mythetech.Framework.Infrastructure.MessageBus.IMessageBus")]
    [InlineData("Mythetech.Framework.Infrastructure.MessageBus.IConsumer`1")]
    [InlineData("Mythetech.Framework.Infrastructure.Plugins.PluginSettings")]
    [InlineData("Mythetech.Framework.Infrastructure.Secrets.SecretManagerState")]
    [InlineData("Mythetech.Framework.Infrastructure.Settings.SettingsBase")]
    [InlineData("Mythetech.Framework.Infrastructure.Settings.Events.SettingsModelChanged`1")]
    [InlineData("Mythetech.Framework.Infrastructure.Shell.IShellExecutor")]
    [InlineData("Mythetech.Framework.Infrastructure.Smoke.ISmokeCheck")]
    public void MovedType_ResolvesByItsFrameworkName(string typeName)
    {
        var type = Type.GetType($"{typeName}, Mythetech.Framework");

        type.ShouldNotBeNull().Assembly.ShouldBe(Core);
    }

    // Apps pass typeof(IConsumer<>).Assembly to mean all of the Framework's consumers.
    [Fact(DisplayName = "Every Framework consumer the bus scan registers is in Core")]
    public void ScannedConsumers_AreAllInCore()
    {
        BusAssemblyScan.Get(Core).Consumers.ShouldNotBeEmpty();
        BusAssemblyScan.Get(Framework).Consumers.ShouldBeEmpty();
        BusAssemblyScan.Get(Framework).QueryHandlers.ShouldBeEmpty();
    }

    // Apps pass typeof(SettingsBase).Assembly to mean all of the Framework's settings.
    [Fact(DisplayName = "Scanning the SettingsBase assembly finds every Framework settings section")]
    public void ScannedSettings_AreAllInCore()
    {
        DiscoveredSettings(typeof(SettingsBase).Assembly).ShouldBe(
            [typeof(McpSettings), typeof(PluginSettings), typeof(PrivacySettings), typeof(SecretManagerSettings)],
            ignoreOrder: true);
        DiscoveredSettings(Framework).ShouldBeEmpty();
    }

    private static List<Type> DiscoveredSettings(Assembly assembly)
    {
        var services = new ServiceCollection();
        services.RegisterSettingsFromAssembly(assembly);

        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptions<SettingsRegistrationOptions>>().Value.DiscoveredSettingsTypes;
    }
}

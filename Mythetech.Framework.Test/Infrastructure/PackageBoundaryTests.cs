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

public class PackageBoundaryTests
{
    private static readonly Assembly Framework = typeof(IMessageBus).Assembly;
    private static readonly Assembly Components = typeof(MtButton).Assembly;

    [Fact(DisplayName = "Infrastructure is in Mythetech.Framework and UI is in Mythetech.Framework.Components")]
    public void Packages_AreNamedForWhatTheyHold()
    {
        Framework.GetName().Name.ShouldBe("Mythetech.Framework");
        Components.GetName().Name.ShouldBe("Mythetech.Framework.Components");
        typeof(PluginLoader).Assembly.ShouldBe(Components);
    }

    [Fact(DisplayName = "Mythetech.Framework references no UI library")]
    public void Framework_ReferencesNoUiLibrary()
    {
        var uiReferences = Framework.GetReferencedAssemblies()
            .Select(reference => reference.Name!)
            .Where(name => name.StartsWith("MudBlazor") || name.StartsWith("Microsoft.AspNetCore") || name == "Microsoft.JSInterop");

        uiReferences.ShouldBeEmpty();
    }

    // Compiled libraries with no UI look for these in Mythetech.Framework.
    [Theory(DisplayName = "An infrastructure type resolves by its Mythetech.Framework name")]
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
    public void InfrastructureType_ResolvesByItsFrameworkName(string typeName)
    {
        var type = Type.GetType($"{typeName}, Mythetech.Framework");

        type.ShouldNotBeNull().Assembly.ShouldBe(Framework);
    }

    // Apps pass typeof(IConsumer<>).Assembly to mean all of the Framework's consumers.
    [Fact(DisplayName = "Every consumer the bus scan registers is in Mythetech.Framework, not Components")]
    public void ScannedConsumers_AreAllInFramework()
    {
        BusAssemblyScan.Get(Framework).Consumers.ShouldNotBeEmpty();
        BusAssemblyScan.Get(Components).Consumers.ShouldBeEmpty();
        BusAssemblyScan.Get(Components).QueryHandlers.ShouldBeEmpty();
    }

    // Apps pass typeof(SettingsBase).Assembly to mean all of the Framework's settings.
    [Fact(DisplayName = "Scanning the SettingsBase assembly finds every Framework settings section")]
    public void ScannedSettings_AreAllInFramework()
    {
        DiscoveredSettings(typeof(SettingsBase).Assembly).ShouldBe(
            [typeof(McpSettings), typeof(PluginSettings), typeof(PrivacySettings), typeof(SecretManagerSettings)],
            ignoreOrder: true);
        DiscoveredSettings(Components).ShouldBeEmpty();
    }

    private static List<Type> DiscoveredSettings(Assembly assembly)
    {
        var services = new ServiceCollection();
        services.RegisterSettingsFromAssembly(assembly);

        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptions<SettingsRegistrationOptions>>().Value.DiscoveredSettingsTypes;
    }
}

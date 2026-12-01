using Microsoft.Extensions.DependencyInjection;
using Mythetech.Framework.Components.FeatureFlags;
using Mythetech.Framework.Infrastructure.FeatureFlags;
using Mythetech.Framework.Infrastructure.FeatureFlags.Consumers;
using Mythetech.Framework.Infrastructure.MessageBus;
using Mythetech.Framework.Infrastructure.Settings;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.FeatureFlags;

public class FeatureFlagRegistrationTests
{
    [Fact(DisplayName = "Feature flag services resolve in a host that validates scopes")]
    public void FeatureFlags_ResolveWithScopeValidation()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(Substitute.For<ISettingsProvider>());
        services.AddSingleton(Substitute.For<IMessageBus>());
        services.AddFeatureFlags();

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

        Should.NotThrow(() => provider.GetRequiredService<FeatureFlagChangeTracker>());
        Should.NotThrow(() => provider.GetRequiredService<FeatureFlagStateProvider>());
    }
}

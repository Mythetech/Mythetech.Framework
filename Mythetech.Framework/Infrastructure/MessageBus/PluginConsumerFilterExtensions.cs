using Microsoft.Extensions.DependencyInjection;
using Mythetech.Framework.Infrastructure.Plugins;

namespace Mythetech.Framework.Infrastructure.MessageBus;

/// <summary>
/// Extension methods for filtering the consumers of disabled plugins.
/// </summary>
public static class PluginConsumerFilterExtensions
{
    /// <summary>
    /// Add a filter that prevents consumers from disabled plugins from receiving messages.
    /// Requires AddPluginFramework() to be called first.
    /// </summary>
    public static IServiceCollection AddPluginConsumerFilter(this IServiceCollection services)
    {
        return services.AddConsumerFilter<DisabledPluginConsumerFilter>();
    }
}

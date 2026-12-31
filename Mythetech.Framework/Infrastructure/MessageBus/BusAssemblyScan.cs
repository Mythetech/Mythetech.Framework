using System.Reflection;
using System.Runtime.CompilerServices;

namespace Mythetech.Framework.Infrastructure.MessageBus;

// An assembly's consumers and query handlers, found once and reused by every Add* and Use* call that registers it.
internal static class BusAssemblyScan
{
    private static readonly ConditionalWeakTable<Assembly, Result> Cache = new();

    public static Result Get(Assembly assembly) => Cache.GetValue(assembly, Scan);

    private static Result Scan(Assembly assembly)
    {
        var candidates = AssemblyTypes.Get(assembly)
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .Where(t => !IsMcpHandler(t) && !IsFeatureFlagHandler(t) && !IsPluginHandler(t))
            .ToArray();

        var consumers = candidates
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IConsumer<>))
                .Select(i => new ConsumerRegistration(t, i.GetGenericArguments()[0])))
            .Where(c => !c.MessageType.ContainsGenericParameters)
            .Where(c => !IsBlazorComponent(c.ConsumerType))
            .ToArray();

        var queryHandlers = candidates
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>))
                .Select(i => new QueryHandlerRegistration(t, i.GetGenericArguments()[0], i.GetGenericArguments()[1])))
            .Where(h => !IsBlazorComponent(h.HandlerType))
            .ToArray();

        return new Result(consumers, queryHandlers);
    }

    private static bool IsMcpHandler(Type type)
        => type.Namespace?.Contains(".Mcp") == true;

    private static bool IsFeatureFlagHandler(Type type)
        => type.Namespace?.Contains(".FeatureFlags") == true;

    // Only the Framework's own plugin handlers, which the plugin framework registers itself.
    private static bool IsPluginHandler(Type type)
        => type.Namespace?.Contains(".Infrastructure.Plugins") == true && type.Assembly.GetName().Name == "Mythetech.Framework.Components";

    // Matched by name because this package doesn't reference Blazor. Components subscribe themselves once rendered.
    private static bool IsBlazorComponent(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.FullName == "Microsoft.AspNetCore.Components.ComponentBase")
                return true;
        }

        return false;
    }

    internal sealed record Result(ConsumerRegistration[] Consumers, QueryHandlerRegistration[] QueryHandlers);

    internal readonly record struct ConsumerRegistration(Type ConsumerType, Type MessageType);

    internal readonly record struct QueryHandlerRegistration(Type HandlerType, Type MessageType, Type ResponseType);
}

using Hermes.Contracts.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Mythetech.Framework.Components.Kbd;
using Mythetech.Framework.Desktop.Components;
using Mythetech.Framework.Desktop.Environment;
using Mythetech.Framework.Desktop.Hermes;
using Mythetech.Framework.Desktop.Plugins;
using Mythetech.Framework.Desktop.Services;
using Mythetech.Framework.Desktop.Smoke;
using Mythetech.Framework.Desktop.Storage.LiteDb;
using Mythetech.Framework.Infrastructure;
using Mythetech.Framework.Infrastructure.Environment;
using Mythetech.Framework.Infrastructure.Files;
using Mythetech.Framework.Infrastructure.Plugins;
using Mythetech.Framework.Infrastructure.Plugins.Local;
using Mythetech.Framework.Infrastructure.Shell;

namespace Mythetech.Framework.Desktop;

public static class DesktopRegistrationExtensions
{
    public static IServiceCollection AddDesktopServices(this IServiceCollection services, DesktopHost host = DesktopHost.Hermes)
    {
        switch (host)
        {
            case DesktopHost.Hermes:
                services.AddHermesServices();
                break;
            default:
                throw new ArgumentException("Invalid host type", nameof(host));
        }

        services.AddLinkOpenService();
        services.AddCopyToClipboard();
        services.AddPluginStorage();
        services.AddDesktopAssetLoader();
        services.AddDesktopModuleLoader();
        services.AddLocalPluginService();
        services.AddShowFileService();
        services.AddShellExecutor();
        services.AddSingleton<IPlatformDetector, DesktopPlatformDetector>();
        services.AddFrameworkSmokeBridge(HermesSmokeTest.IsEnabled);

        return services;
    }

    public static IServiceCollection AddDesktopAssetLoader(this IServiceCollection services)
    {
        var existing = services.FirstOrDefault(d => d.ServiceType == typeof(IPluginAssetLoader));
        if (existing != null)
        {
            services.Remove(existing);
        }

        services.AddScoped<IPluginAssetLoader, DesktopPluginAssetLoader>();

        return services;
    }

    public static IServiceCollection AddDesktopModuleLoader(this IServiceCollection services)
    {
        var existing = services.FirstOrDefault(d => d.ServiceType == typeof(IPluginModuleLoader));
        if (existing != null)
        {
            services.Remove(existing);
        }

        services.TryAddScoped<PluginModuleInterop>();
        services.AddScoped<IPluginModuleLoader, DesktopPluginModuleLoader>();

        return services;
    }

    public static IServiceCollection AddLocalPluginService(this IServiceCollection services)
    {
        services.AddSingleton<LocalPluginService>();
        services.AddSingleton<ILocalPluginService>(sp => sp.GetRequiredService<LocalPluginService>());

        return services;
    }

    public static IServiceCollection AddLinkOpenService(this IServiceCollection services)
    {
        services.AddTransient<ILinkOpenService, LinkOpenService>();

        return services;
    }

    public static IServiceCollection AddCopyToClipboard(this IServiceCollection services)
    {
        services.AddTransient<ICopyToClipboard, TextCopyClipboardService>();

        return services;
    }

    public static IServiceCollection AddShowFileService(this IServiceCollection services)
    {
        services.AddTransient<IShowFileService, ShowFileService>();

        return services;
    }

    public static IServiceCollection AddShellExecutor(this IServiceCollection services)
    {
        services.AddSingleton<IShellExecutor, ShellExecutor>();

        return services;
    }

    public static IServiceCollection AddRuntimeEnvironment(this IServiceCollection services, bool? development = false, Version? version = null, string baseAddress = "app://")
    {
        return services.AddRuntimeEnvironment(development is true ? DesktopRuntimeEnvironment.Development(version, baseAddress) : DesktopRuntimeEnvironment.Production(version, baseAddress));
    }

    /// <summary>
    /// Registers a runtime environment named after the host's environment, so it agrees with Hermes,
    /// which reads <c>--environment</c> and then <c>DOTNET_ENVIRONMENT</c>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="hostEnvironment">The host's environment, such as <c>HermesBlazorAppBuilder.Environment</c>.</param>
    /// <param name="version">The application version. Defaults to 1.0.0.</param>
    /// <param name="baseAddress">The base address for the application.</param>
    public static IServiceCollection AddRuntimeEnvironment(this IServiceCollection services, IHostEnvironment hostEnvironment, Version? version = null, string baseAddress = "app://")
    {
        return services.AddRuntimeEnvironment(new DesktopRuntimeEnvironment(hostEnvironment.EnvironmentName, version ?? new Version(1, 0, 0), baseAddress));
    }

    public static IServiceCollection AddRuntimeEnvironment(this IServiceCollection services, DesktopRuntimeEnvironment environment)
    {
        services.AddSingleton<IRuntimeEnvironment>(environment);
        return services;
    }

    public static IServiceCollection AddFileOperations(this IServiceCollection services)
    {
        services.AddSingleton<IFileOperations, SystemFileOperations>();

        services.AddSingleton<IFileReader>(sp => sp.GetRequiredService<IFileOperations>());
        services.AddSingleton<IFileWriter>(sp => sp.GetRequiredService<IFileOperations>());
        services.AddSingleton<IFileManager>(sp => sp.GetRequiredService<IFileOperations>());

        return services;
    }

    public static IServiceCollection AddDirectoryOperations(this IServiceCollection services)
    {
        services.AddSingleton<IDirectoryOperations, SystemDirectoryOperations>();

        return services;
    }

    public static IServiceCollection AddFileSystemOperations(this IServiceCollection services)
    {
        services.AddFileOperations();
        services.AddDirectoryOperations();

        return services;
    }
}

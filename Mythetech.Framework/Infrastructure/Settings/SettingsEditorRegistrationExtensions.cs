using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Mythetech.Framework.Components.Settings.Editors;

namespace Mythetech.Framework.Infrastructure.Settings;

/// <summary>
/// Extension methods for registering the settings framework with its Blazor editors.
/// </summary>
public static class SettingsEditorRegistrationExtensions
{
    /// <summary>
    /// Adds the settings framework services, including the default editor components.
    /// Call this before registering any settings models.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddSettingsFramework(this IServiceCollection services)
    {
        services.AddSettingsCore();

        // Register the editor registry with default editors and custom overrides
        services.AddSingleton<ISettingsEditorRegistry>(sp =>
        {
            var registry = new SettingsEditorRegistry();

            // Register default editors for built-in types
            registry.RegisterEditor(typeof(bool), typeof(BoolSettingEditor));
            registry.RegisterEditor(typeof(int), typeof(IntSettingEditor));
            registry.RegisterEditor(typeof(double), typeof(DoubleSettingEditor));
            registry.RegisterEditor(typeof(string), typeof(StringSettingEditor));
            registry.RegisterEditor(typeof(Enum), typeof(EnumSettingEditor));

            // Apply custom editor overrides from options
            var options = sp.GetService<IOptions<SettingsEditorOptions>>();
            if (options?.Value.CustomEditors != null)
            {
                foreach (var (dataType, editorType) in options.Value.CustomEditors)
                {
                    registry.RegisterEditor(dataType, editorType);
                }
            }

            return registry;
        });

        return services;
    }

    /// <summary>
    /// Registers a custom settings editor for a specific data type.
    /// The custom editor will override any default editor for that type.
    /// </summary>
    /// <typeparam name="TDataType">The data type to provide an editor for.</typeparam>
    /// <typeparam name="TEditor">The Blazor component type that renders the editor.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection RegisterCustomSettingsEditor<TDataType, TEditor>(this IServiceCollection services)
        where TEditor : ComponentBase
    {
        services.Configure<SettingsEditorOptions>(options =>
            options.CustomEditors[typeof(TDataType)] = typeof(TEditor));
        return services;
    }

    /// <summary>
    /// Registers a custom settings editor for a specific data type.
    /// The custom editor will override any default editor for that type.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="dataType">The data type to provide an editor for.</param>
    /// <param name="editorType">The Blazor component type that renders the editor.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection RegisterCustomSettingsEditor(
        this IServiceCollection services,
        Type dataType,
        Type editorType)
    {
        if (!typeof(ComponentBase).IsAssignableFrom(editorType))
        {
            throw new ArgumentException(
                $"Editor type {editorType.Name} must inherit from ComponentBase.",
                nameof(editorType));
        }

        services.Configure<SettingsEditorOptions>(options =>
            options.CustomEditors[dataType] = editorType);
        return services;
    }
}

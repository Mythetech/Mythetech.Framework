# Packages

`Mythetech.Framework` holds the infrastructure that doesn't depend on Blazor or MudBlazor. `Mythetech.Framework.Components` depends on it and adds the Blazor UI. Both use the same namespaces, such as `Mythetech.Framework.Infrastructure.MessageBus`.

## Which package to reference

| Project | Reference |
|---------|-----------|
| A Blazor app, component library or plugin | `Mythetech.Framework.Components`, which brings in `Mythetech.Framework` |
| A class library with no UI, such as an app's `*.Core` project | `Mythetech.Framework` |
| An app with a UI other than Blazor | `Mythetech.Framework` |

## What they contain

| In `Mythetech.Framework` | In `Mythetech.Framework.Components` |
|---------|--------------------------|
| Message bus | `ComponentConsumer<T>` |
| Settings, storage and `AddSettingsCore()` | Settings editors and `AddSettingsFramework()` |
| Feature flags | `FeatureFlagView` and the other feature flag components |
| `ShowNotification`, `CopyToClipboard` | `AddNotification`, `ShowDialog` |
| MCP server and tools | MCP dialog and menu |
| Secrets, shell, files, queues, variables, initialization, smoke checks, telemetry | Plugins, key bindings, JS guards |

`Mythetech.Framework` defines interfaces such as `IShellExecutor`, `ISettingsStorage` and `ISecretManager`. Their desktop and browser implementations are in `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly`, which depend on Blazor.

The CSS and JS in Components are served from `_content/Mythetech.Framework/`, such as `_content/Mythetech.Framework/mythetech.css`.

## Setup without Blazor

```csharp
services.AddLogging();
services.AddMessageBus(typeof(Program).Assembly, typeof(IConsumer<>).Assembly);
services.AddSettingsCore();
services.AddSettingsStorage<MySettingsStorage>();
services.RegisterSettingsFromAssembly(typeof(Program).Assembly);

var provider = services.BuildServiceProvider();
provider.UseMessageBus(typeof(Program).Assembly, typeof(IConsumer<>).Assembly);
await provider.LoadPersistedSettingsAsync();
```

`typeof(IConsumer<>).Assembly` includes the Framework's own consumers, such as the one that saves changed settings.

## Notifications

Publish `ShowNotification` from State classes and services. It has no UI type, so the same code works with any UI:

```csharp
await bus.PublishAsync(new ShowNotification("Saved", NotificationSeverity.Success));
```

In a Blazor desktop app, `MythetechProviders` shows it as a snackbar. An app with another UI consumes the message and shows it its own way.

# Core

`Mythetech.Framework.Core` holds the Framework's infrastructure that doesn't depend on Blazor or MudBlazor. Its types use the same namespaces as the rest of the Framework, such as `Mythetech.Framework.Infrastructure.MessageBus`.

## Which package to reference

| Project | Reference |
|---------|-----------|
| A Blazor app or component library | `Mythetech.Framework`, which brings in Core |
| A class library with no UI, such as an app's `*.Core` project | `Mythetech.Framework.Core` |
| An app with a UI other than Blazor | `Mythetech.Framework.Core` |

## What it contains

| In Core | In `Mythetech.Framework` |
|---------|--------------------------|
| Message bus | `ComponentConsumer<T>` |
| Settings, storage and `AddSettingsCore()` | Settings editors and `AddSettingsFramework()` |
| Feature flags | `FeatureFlagView` and the other feature flag components |
| `ShowNotification`, `CopyToClipboard` | `AddNotification`, `ShowDialog` |
| MCP server and tools | MCP dialog and menu |
| Secrets, shell, files, queues, variables, initialization, smoke checks, telemetry | Plugins, key bindings, JS guards |

Core defines interfaces such as `IShellExecutor`, `ISettingsStorage` and `ISecretManager`. Their desktop and browser implementations are in `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly`, which depend on Blazor.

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

# Plugin Lifecycle

This document covers how plugins are loaded, enabled/disabled, and removed.

## Loading Plugins

### From Directory (Desktop)

```csharp
// Load all plugins from a directory
await app.Services.UsePluginsAsync("plugins");
```

**Discovery Process:**
1. Deletes every folder marked for removal, every install folder without a DLL (which an interrupted install leaves), and every install folder older than its plugin's newest (`PluginInstallLayout.PrepareForLoad`)
2. Picks the folders to load: the newest `install-*` folder that holds a DLL for each plugin, each plugin folder that holds DLLs directly, and the directory itself when it holds loose DLLs
3. Creates a new `PluginLoadContext` for each folder, resolving through the plugin's `.deps.json` when the folder has one beside its DLL
4. Loads the folder's DLLs into that context, except assemblies the host provides, which come from the host
5. Identifies assemblies that reference `Mythetech.Framework.Components` and implement `IPluginManifest`
6. Loads manifest and discovers component types
7. Registers with `PluginState`

**Directory Structure:**
```
plugins/
├── PluginA/
│   ├── install-202611091200000000000/   ← retired, deleted at the next startup
│   │   ├── .removed
│   │   └── PluginA.dll
│   └── install-202611100900000000000/   ← loaded
│       ├── PluginA.dll
│       └── PluginA.deps.json
└── PluginB/                             ← a plugin copied in by hand
    ├── PluginB.dll
    └── SomeDependency.dll
```

### Installing and Upgrading

`IPluginInstaller` installs a plugin package (a zip or a bare DLL) from a URL or a stream without a restart:

```csharp
var result = await installer.InstallFromUrlAsync(registryEntry.Uri, registryEntry.Id);
// result.Succeeded, result.Plugins, and result.Message to show the user
```

Each install goes into a new `{key}/install-{timestamp}` folder under the plugins directory, loads into a fresh `PluginLoadContext`, and replaces any registered plugin with the same ID. The replaced plugin's folder gets a `.removed` marker and is deleted at the next startup, before anything loads, so a loaded DLL is never deleted. The second argument is the install key, which names the plugin's folder: pass the registry entry's `Id`. If nothing in the package loads, the previous version stays registered and the result says the update failed, and an install interrupted before its plugin loads is deleted at the next startup.

`ImportFromFileAsync(dllPath)` loads a DLL where it is and registers it for this session only.

### From Assembly (WebAssembly)

```csharp
// Load from referenced assembly
await app.Services.UsePluginAsync(typeof(MyPlugin.Manifest).Assembly);
```

WebAssembly doesn't support dynamic assembly loading, so plugins must be referenced at compile time.

### PluginLoader Details

The `PluginLoader` class handles discovery:

```csharp
public class PluginLoader
{
    // Load single plugin
    public PluginInfo? LoadPlugin(string dllPath);
    public PluginInfo? LoadPlugin(Assembly assembly, string? sourcePath = null);

    // Load all from directory, one context per folder
    public IReadOnlyList<PluginInfo> LoadPluginsFromDirectory(string pluginDirectory);

    // Load one folder into a new context
    public IReadOnlyList<PluginInfo> LoadPluginsFromFolder(string folder, bool isLocal = false);
}
```

## Dependency Isolation

Each plugin folder gets its own collectible `PluginLoadContext`, created fresh on every load:

```csharp
public class PluginLoadContext : AssemblyLoadContext
{
    public PluginLoadContext(string pluginDirectory, string? mainAssemblyPath = null);
}
```

**Resolution Order:**
1. Assemblies the host provides (anything already loaded in the default context, such as `Mythetech.Framework` and `MudBlazor`, or anything the default context can load by name, which includes a single-file app's bundled assemblies) always resolve to the host's copy, even when the plugin folder carries its own or the plugin was built against a newer version
2. The plugin's `.deps.json`, when `mainAssemblyPath` has one
3. `{pluginDirectory}/{name}.dll`

Sharing the host's copies keeps plugin types compatible with the host's. Two folders with the same assembly name, such as two versions of one plugin, load side by side. Earlier copies stay in memory until the app restarts.

## Plugin State

### PluginState Manager

Singleton managing all loaded plugins:

```csharp
public class PluginState
{
    // All loaded plugins
    public IReadOnlyList<PluginInfo> Plugins { get; }

    // Only enabled plugins (respects PluginsActive)
    public IReadOnlyList<PluginInfo> EnabledPlugins { get; }

    // Global enable/disable
    public bool PluginsActive { get; set; }

    // Enabled component types
    public IReadOnlyList<Type> EnabledMenuComponents { get; }
    public IReadOnlyList<Type> EnabledContextPanelComponents { get; }
}
```

### PluginInfo

Runtime representation of a loaded plugin:

```csharp
public class PluginInfo
{
    public IPluginManifest Manifest { get; }
    public Assembly Assembly { get; }
    public bool IsEnabled { get; set; }
    public DateTime LoadedAt { get; }
    public string? SourcePath { get; }

    // Discovered components
    public IReadOnlyList<Type> MenuComponents { get; }
    public IReadOnlyList<Type> ContextPanelComponents { get; }
    public IReadOnlyList<PluginComponentMetadata> MenuComponentsMetadata { get; }
    public IReadOnlyList<PluginComponentMetadata> ContextPanelComponentsMetadata { get; }

    // Version comparison
    public bool IsNewerThan(Version other);
    public bool IsSameVersion(Version other);
    public bool IsOlderThan(Version other);
}
```

## Enable/Disable

### Enabling a Plugin

```csharp
var pluginState = services.GetRequiredService<PluginState>();
await pluginState.EnablePluginAsync("com.example.myplugin");
```

**Flow:**
1. `PluginEnabling` event fires (cancellable)
2. If not cancelled, `IsEnabled` set to `true`
3. `PluginEnabled` event fires
4. `StateChanged` event fires
5. Components now render and receive messages

### Disabling a Plugin

```csharp
await pluginState.DisablePluginAsync("com.example.myplugin");
```

**Flow:**
1. `PluginDisabling` event fires (cancellable)
2. If not cancelled, `IsEnabled` set to `false`
3. `PluginDisabled` event fires
4. `StateChanged` event fires
5. Components stop rendering, messages filtered

### Global Toggle

```csharp
// Disable all plugins
pluginState.PluginsActive = false;

// Re-enable all plugins
pluginState.PluginsActive = true;
```

## Lifecycle Events

```csharp
public class PluginState
{
    // Before enabling (can cancel)
    public event EventHandler<PluginLifecycleEventArgs>? PluginEnabling;

    // After enabling
    public event EventHandler<PluginLifecycleEventArgs>? PluginEnabled;

    // Before disabling (can cancel)
    public event EventHandler<PluginLifecycleEventArgs>? PluginDisabling;

    // After disabling
    public event EventHandler<PluginLifecycleEventArgs>? PluginDisabled;

    // Any state change
    public event EventHandler? StateChanged;
}
```

**Event Args:**

```csharp
public class PluginLifecycleEventArgs : EventArgs
{
    public PluginInfo Plugin { get; }
    public bool Cancel { get; set; }  // Set to true to cancel
}
```

**Cancellation Example:**

```csharp
pluginState.PluginDisabling += (sender, args) =>
{
    if (args.Plugin.Manifest.Id == "critical.plugin")
    {
        args.Cancel = true;  // Prevent disabling
    }
};
```

## Removing Plugins

```csharp
await pluginState.RemovePluginAsync("com.example.myplugin");
```

**Flow:**
1. Disables plugin if enabled
2. Removes from plugin list
3. Deletes the plugin's stored data through the storage factory and clears its in-memory state
4. Unloads its `PluginLoadContext`
5. Marks the plugin's folder under the plugins directory for deletion at the next startup, since a loaded DLL can't be deleted on Windows
6. `StateChanged` event fires

A local plugin is handed to `ILocalPluginService.RemoveAsync` instead: it stops being tracked, any installed plugin it replaced loads back, and its stored data and build output are kept.

### Persistent Data Cleanup

Removal deletes an installed plugin's stored data straight away, without a prompt. The built-in menus ask the user to confirm the delete first, and that confirmation is the only one. `IPersistentPlugin.PromptDeleteOnRemove` isn't read when a plugin is removed.

## Upgrades

### Automatic Upgrade Detection

```csharp
// Registers or upgrades if newer version
await pluginState.RegisterOrUpgradePluginAsync(newPluginInfo);
```

**Behavior:**
- Same version: Rejected (duplicate)
- Newer version: Replaces existing
- Older version: Rejected

### Manual Upgrade Check

```csharp
var existing = pluginState.GetPlugin("com.example.plugin");
var newVersion = new Version(2, 0, 0);

if (existing != null && existing.IsOlderThan(newVersion))
{
    // Safe to upgrade
}
```

## Message Bus Filtering

`DisabledPluginConsumerFilter` prevents disabled plugins from receiving messages:

```csharp
public class DisabledPluginConsumerFilter : IConsumerFilter
{
    public bool ShouldInvoke<TMessage>(IConsumer<TMessage> consumer, TMessage message)
    {
        // Returns false if consumer's assembly belongs to disabled plugin
        // Also returns false if PluginsActive is false
    }
}
```

This is automatically registered when using `AddPluginFramework()`.

## Component Discovery

When loading a plugin, the framework discovers:

1. **Menu Components** - Classes inheriting from `PluginMenu`
2. **Context Panel Components** - Classes inheriting from `PluginContextPanel`

**Metadata Extraction:**
1. Check for `PluginComponentMetadataAttribute`
2. Fall back to property reflection
3. Apply defaults (icon, title, order)

## Error Handling

### Load Errors

```csharp
var plugins = loader.LoadPluginsFromDirectory("plugins");
// Failed plugins are logged but don't prevent others from loading
```

### Runtime Errors

`PluginGuard` catches rendering errors:

```razor
<PluginGuard PluginInfo="@plugin" ShowErrorDetails="true">
    <DynamicComponent Type="@componentType" />
</PluginGuard>
```

Displays error message and optionally stack trace without crashing the host.

## Lifecycle Diagram

```
                    ┌─────────────┐
                    │   DLL File  │
                    └──────┬──────┘
                           │
                    PluginLoader.LoadPlugin()
                           │
                           ▼
                    ┌─────────────┐
                    │  PluginInfo │
                    │ (Disabled)  │
                    └──────┬──────┘
                           │
              PluginState.RegisterPluginAsync()
                           │
                           ▼
                    ┌─────────────┐
                    │  Registered │◄────────────────────┐
                    │  (Enabled)  │                     │
                    └──────┬──────┘                     │
                           │                            │
         ┌─────────────────┼─────────────────┐          │
         │                 │                 │          │
  DisablePluginAsync() StateChanged()  EnablePluginAsync()
         │                 │                 │          │
         ▼                 ▼                 ▼          │
    ┌─────────────┐  ┌───────────┐    ┌───────────┐    │
    │  Disabled   │  │    UI     │    │  Enabled  │────┘
    │(no messages)│  │  Updates  │    │(messages) │
    └──────┬──────┘  └───────────┘    └───────────┘
           │
   RemovePluginAsync()
           │
           ▼
    ┌─────────────┐
    │   Removed   │
    │(cleanup opt)│
    └─────────────┘
```

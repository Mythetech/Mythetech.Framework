# Changelog

## [0.25.0] - 2026-12-30

### Added

- `Mythetech.Framework.Components`, a package with everything that needs Blazor or MudBlazor: the components, dialogs, settings editors, key bindings, plugins, CSS and JS. It depends on `Mythetech.Framework`
- `AddSettingsCore()` adds settings without the Blazor editors, for apps that reference only `Mythetech.Framework`
- `ShowNotification(message, severity)` asks for a notification without a MudBlazor type, so State classes can publish it. `SnackbarCommandProvider` shows it the same way as `AddNotification`, which still works

### Changed

- **Breaking:** `Mythetech.Framework` no longer contains components or references Blazor or MudBlazor. It keeps the message bus, settings, feature flags, secrets, shell, files, MCP, initialization, smoke checks, queues, variables and telemetry, so a class library or an app with another UI can use it. To update:
  - A project that uses the components references `Mythetech.Framework.Components` instead. `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` bring it in too. Namespaces and `_content/Mythetech.Framework/` paths are the same, so source and HTML don't change
  - Plugins, and libraries that use the components, must be rebuilt against `Mythetech.Framework.Components`. An app can't load a plugin compiled against an earlier version
- `AddSettingsFramework()` and `RegisterCustomSettingsEditor()` are in `SettingsEditorRegistrationExtensions`, and `AddPluginConsumerFilter()` is in `PluginConsumerFilterExtensions`. Calls written as extension methods compile as before

### Notes

- `Mythetech.Framework`, `Mythetech.Framework.Components`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` are all `0.25.0`. `Mythetech.Framework.AI.Generator` stays at `0.24.3`

## [0.24.4] - 2026-12-24

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.5.5, from 1.5.0. See the Hermes changelog for the full list. These change how an existing app behaves:
  - Windows: a native menu item's shortcut runs the item while the page has the keyboard, and the page no longer receives that key. If a menu item and an `MtKeyBindings` action share a shortcut, only the menu item runs, and `MtKeyBindingRecorder` can't record the shortcut of an enabled item. The page keeps the editing keys, such as Ctrl+C and Ctrl+Z
  - Windows: F5 and Ctrl+R reload the page only when `DevToolsEnabled` is on. The page still receives the keys
  - Windows: each app keeps its web storage in a folder of its own, so `localStorage`, IndexedDB and cookies start empty once after the update. The Framework's desktop storage is in files and isn't affected
  - Windows: an app that calls `HermesWindow.Prewarm()` and registers a custom scheme names the scheme there, such as `HermesWindow.Prewarm("art")`, or registering it throws
  - macOS: quitting asks the window's `OnCloseRequested` handler, as the close button does. On macOS and Linux, so does `HermesWindow.Close()`. Restarting for an update still asks only `IUpdateRestartGuard`

### Fixed

- Desktop, on Linux: the open and save dialogs show files when they have a filter, as the plugin picker's does. They showed only folders
- Desktop, on Linux: the page keeps updating while it sends the app many messages
- Desktop, on Windows: native menu items in submenus can be changed while the app runs, and an item stays disabled or checked when its label changes

### Notes

- Only `Mythetech.Framework.Desktop` moves to `0.24.4`. `Mythetech.Framework` and `Mythetech.Framework.AI.Generator` stay at `0.24.3`, and `Mythetech.Framework.WebAssembly` at `0.24.0`
- Apps that reference `Mythetech.Hermes` or `Mythetech.Hermes.Blazor` directly must remove those references, or move them to at least 1.5.5. A lower direct version than the one `Mythetech.Framework.Desktop` depends on fails restore with NU1605 (package downgrade)

## [0.24.3] - 2026-12-24

### Added

- `ShellCommand.OutputEncoding` and `WithOutputEncoding(Encoding)` choose how a command's output is read when it isn't UTF-8
- `SecretManagerState.SetSecretAsync(key, value)` saves a secret with the current manager and drops the cached copy

### Changed

- Desktop, on Windows: `ShellExecutor` reads a command's output as UTF-8 instead of in the system code page, so accented letters from tools that write UTF-8, such as git, gh and node, come through. Plain ASCII output reads the same as before
  - A program that writes in the system code page was read correctly before, and now shows a replacement character for each accented letter. Set `OutputEncoding` for it, or switch it to UTF-8 if it can, as Python does with `PYTHONUTF8=1`
  - A program that writes in the console's older code page, as many built-in Windows commands do, was misread before and still is. `OutputEncoding` fixes that too
- Generated `[ToolRequest]` tools have no time limit of their own, so the MCP server's Tool Timeout setting (60 seconds by default) decides. They used to stop waiting at 30 seconds whatever the setting. An app that calls a tool through `McpToolInvoker` should pass a cancellation token if it wants a limit. Rebuild with `Mythetech.Framework.AI.Generator` 0.24.3 to get this

### Fixed

- Desktop, on Windows: `ShellExecutor` writes a command's input as UTF-8, without a byte order mark. It used the system code page, so a patch piped to `git apply` could commit damaged accented letters
- Desktop: a failed update download shows an error and a Retry button in `UpdateProgressDialog`, and a Retry button in `UpdateNotificationBanner`. Both kept showing the download as running
- Desktop: a failed update check in the Updates settings says so instead of "You're running the latest version!", and doesn't count as the last check
- Desktop: "Restart to Update" in the Updates settings asks `IUpdateRestartGuard`. 0.24.2 missed that button
- Desktop: `ShowFolderAsync` on macOS shows an app bundle, or a link to one, in Finder instead of starting the app
- Desktop: `ShowFileAsync` and `ShowFolderAsync` handle a quote in a path on macOS and a space or a quote on Linux
- A plugin that is deleted and installed again stays on after a restart. Deleting it left it in the saved list of disabled plugins
- A secret changed in the Secret Manager dialog is used at once. With a manager that can't list its secrets, such as the system keychain, the old value stayed until a restart
- Desktop: a 1Password item without a password field returns its credential, or else its first concealed field. An API Credential item could return its username
- Desktop, on Linux:
  - A secret name can contain spaces
  - Test Connection works. It always failed
  - Reading a secret that doesn't exist returns `NotFound` instead of `Unknown`. `secret-tool` answers the same way when the prompt to unlock the keyring is dismissed, so that returns `NotFound` too
- Desktop, on Windows: a secret over 1,280 characters, the most Credential Manager holds, is refused with that reason instead of an error number
- Pressing Space on a focused `MtSwitch` toggles it. It toggled twice, so nothing changed

### Notes

- `Mythetech.Framework`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.AI.Generator` move to `0.24.3`. `Mythetech.Framework.WebAssembly` stays at `0.24.0`

## [0.24.2] - 2026-12-24

### Added

- Desktop: `IUpdateRestartGuard`. Register one as a singleton and `UpdateNotificationBanner` and `UpdateProgressDialog` ask it before they restart the app to install an update, so an app can ask about unsaved work. Returning false keeps the app running with the update still downloaded. Without a guard nothing changes
- Desktop: `IUpdateService.TryApplyUpdateAndRestartAsync()` asks the guard and then restarts. An app with a restart button of its own should call it instead of `ApplyUpdateAndRestart()`, which never asks

### Security

- `Microsoft.Extensions.Validation` is at least `10.0.16` on .NET 10. MudBlazor brought in `10.0.1`, which has a denial of service vulnerability (CVE-2026-136568) and failed the build's package audit

## [0.24.1] - 2026-12-03

### Added

- `MtDatePicker`, a date field the height of `MtTextField` and `MtSelect` (36px) that opens MudBlazor's calendar to pick a day. A dense `MudDatePicker` stands about 40px, taller than the fields beside it in a filter row
  - It takes `Value` and `ValueChanged` like the other `Mt` inputs, so replacing a `MudDatePicker` means `Date` and `DateChanged` become `Value` and `ValueChanged`, and `Variant`, `Editable` and `Margin` go
  - `Label`, `Placeholder`, `DateFormat` (the culture's short date by default), `Clearable`, `ReadOnly`, `Disabled`, `MinDate` and `MaxDate`
  - Like the other `Mt` inputs, it keeps showing the picked date when the parent only listens to `ValueChanged`, and a new `Value` from the parent replaces it
  - The calendar opens below the field's left edge. MudBlazor keeps a popover inside the window's left and top edges but not its right, so give a picker near the right edge `AnchorOrigin="Origin.BottomRight"` and `TransformOrigin="Origin.TopRight"`
- `MtSelect.ReadOnly`. A read-only select shows its value and stays focusable at full strength, but doesn't open. `MtTextField` and `MtNumericField` already had `ReadOnly`, so a locked filter row no longer needs `Disabled` on its selects
- `MtTextField.AdornmentAriaLabel` names the adornment button. The dense `ProtectedTextField` uses it to name its visibility toggle "Show Password", as the standard one already did
- `MythetechFrameworkIcons.CalendarToday`
- `VirtualizeContainer.AnchorToEnd`, for logs and consoles. The list opens at its last item and keeps new items in view as they are added; once the user scrolls up it stays put, and scrolling back to the bottom resumes it. It uses Blazor's `Virtualize.AnchorMode` (`VirtualizeAnchorMode.End`), so it needs .NET 11; on .NET 10 the list doesn't follow its end. An app that scrolls to each new item by hand can drop that code

### Changed

- `MtNumericField` with `Clearable` keeps the clear button's place, hidden, while the field is empty, read-only or disabled, as `MtTextField` does since 0.24.0, so the spinners don't move when a value appears

### Fixed

- `MtNumericField` gets the fixes `MtTextField` got in 0.23.0 and 0.24.0:
  - Typing isn't written back to the browser on each keystroke, which lost keys on Blazor Server
  - A parent that sets `Value` from `ValueChanged` no longer rewrites the text, so a typed decimal point (`1.`) stays, and an echo of an earlier keystroke no longer takes out the keys typed since
  - A typed number outside `Min` or `Max` sends the clamped value but keeps the digits as typed until the field is left. With `Min="10"`, the first `1` of `15` used to turn into `10`
  - It no longer sets its own `Value` parameter, and the spinners step from the value the field shows, including when the parent only listens to `ValueChanged`
  - A read-only or disabled field's clear button is hidden and disabled. Before, it showed and cleared the value
  - A field with a `Label` ties it to the input with `for` and an id (the caller's `id` when given), and the clear button is named "Clear"
- `MtSelect` no longer sets its own `Value` parameter. A parent render that repeats the old `Value` keeps the picked item, and a new `Value` from the parent still replaces it
- An open `MtSelect` closes when it becomes disabled. Before, its list stayed open and an item could still be picked
- `MtTextField` with `InputType.Number` reads and writes numbers with a decimal point in every culture. In a culture with a decimal comma, such as German, the browser's `1.5` was read as 15, and 1.5 was written as `1,5`, which a number input doesn't show
- Clearing an `MtTextField` or `MtNumericField` that the parent removes in response no longer throws. The field focused its removed input after sending the clear
- `VirtualizeContainer` items keep the size they set. As flex items they shrank to their content once the list overflowed, so a 32px row came out about 21px

### Notes

- Only `Mythetech.Framework` moves, to `0.24.1`. `Mythetech.Framework.Desktop`, `Mythetech.Framework.WebAssembly` and `Mythetech.Framework.AI.Generator` stay at `0.24.0`

## [0.24.0] - 2026-11-30

A baseline release for the apps to move to together. Apart from the package minimums under Notes, it is not breaking for an app on 0.23.x; apps on 0.21 or 0.22 should also read "Upgrading from 0.21 or 0.22" below.

### Added

- `AddRuntimeEnvironment(IHostEnvironment, Version?, string)` registers the desktop runtime environment under the host's environment name, so it agrees with Hermes, which reads `--environment` and then `DOTNET_ENVIRONMENT`. Pass `HermesBlazorAppBuilder.Environment`. The existing overloads are unchanged
- `IQueueFactory.GetQueueNamesAsync()`. Its default implementation answers from `GetQueueNames()`, and the WebAssembly factory implements it without blocking

### Changed

- MudBlazor 9.14.0, from 9.11.0. It includes a fix for a focus loop in `MudMask` in Blazor Hybrid after the window loses focus
- `VelopackUpdateService.CheckForUpdatesOnStartupAsync` doesn't check on a smoke run, so apps no longer need their own skip
- Publishing `ShowDialog` returns once the dialog is shown. It used to hold the publisher, often a message consumer, until the dialog closed
- `MtTextField` with `Clearable` keeps the clear button's place, hidden, while the field is empty, read-only or disabled, so typing the first character or disabling the field no longer changes the width of a field with no set width
- `IFeatureFlagService` is registered as a singleton instead of scoped. It holds only singletons, and the singleton `DefaultFeatureFlagStateProvider` that depends on it threw "Cannot consume scoped service" in hosts that validate scopes, such as ASP.NET and WebAssembly in Development
- `Mythetech.Framework.AI.Generator` references Roslyn 5.0.0, the compiler in the .NET 10 SDK, instead of 5.9.0. A generator that references a newer Roslyn than the compiler running it doesn't load (CS9057), so apps building with the .NET 10 SDK got no generated MCP tools

### Deprecated

- `IQueueFactory.GetQueueNames()`. Use `GetQueueNamesAsync()`; the WebAssembly factory blocks on async to answer the sync member

### Fixed

- `MtButton`, `MtBadge`, `MtCopyButton` and `MtNavLink` pass attributes they don't declare, such as `aria-label` and `data-testid`, to their element. Before, they dropped them, as `MtIconButton` did before 0.23.4
- A collapsed `MtNavLink`, which shows only its icon, is named by its `Text` unless it is given an `aria-label`. Before, a screen reader announced it with no name
- `MtTextField`:
  - The parent can set the field to a value it sent earlier. Before, once the field had sent a value, the parent setting that value again was ignored, such as a find bar filled with a word the user had typed before
  - An echo of an earlier keystroke from a parent that stores the value after an `await` no longer takes out the keys typed since. The field tracks the values it has sent and treats only those as echoes
  - With `Immediate="false"`, a committed edit sends `ValueChanged` once. It used to send on change and again on blur, and on every blur with no edit
  - With a non-string `T`, text the type can't hold, such as `99999999999` for an `int`, is ignored like other unparseable text. Before, `OverflowException` and `InvalidCastException` escaped the event handler
  - A read-only or disabled field's clear button is hidden and disabled. Before, it showed and cleared the value
  - A field with a `Label` ties it to the input with `for` and an id (the caller's `id` when given), and the clear button is named "Clear"
- `SecretManagerDialog` renders the secret list from `SecretManagerState` instead of keeping its own filtered copy refreshed through `ContinueWith`
- `VelopackUpdateService` publishes `UpdateDownloadProgress` in order and before `UpdateDownloadCompleted` or `UpdateDownloadFailed`. Each report was published fire-and-forget, so progress could arrive after completion
- The HTTP MCP transport:
  - A request queued as the transport stopped is no longer delivered after it restarts. Its client had already been answered with an error, and the tool ran anyway
  - The last port it falls back to is one the OS picks. That fallback was port 0, which `HttpListener` refuses, so an app whose configured port and three fallbacks were taken had no MCP server
  - A request whose `Origin` header isn't a URL, such as `null`, is refused with 403. It used to fail with a 500 and an error log
- The `McpServerOptions.HttpTokenFilePath` docs say the token file is owner-only on macOS and Linux and takes its folder's permissions on Windows
- The `ShellCommand.Arguments` docs say `ShellQuoting` applies when the command runs through a shell. Without one, .NET splits the string by Windows rules on every platform, so its POSIX quotes don't apply

### Upgrading from 0.21 or 0.22

The breaking changes between 0.21.x and this release, gathered from the entries below:

- Key bindings (0.23.0): binary-breaking, so code built against 0.22.x, plugins included, must be recompiled. `KeyBindingDefinition`'s constructor and `Deconstruct` and `KeyBindingBuilder.Add` changed signature; anything implementing `IKeyBindingService` adds `GetAll(KeyBindingScope)`, and anything implementing `IKeyBindingRegistry` or `IKeyBindingService` adds `GetReserved`
- Plugins (0.23.0): `PluginContext.Services` is removed; each plugin folder loads into its own `PluginLoadContext` and uses the host's copy of shared assemblies; `DefaultPluginUrlLoadDialog.PluginsDirectory` is removed; `DesktopPluginAssetLoader`'s constructor takes `(IJSRuntime, ILogger<DesktopPluginAssetLoader>, PluginState?)`
- Hermes 1.5 (0.23.5): smoke mode types moved from `Hermes.Blazor.Diagnostics` to `Hermes.Diagnostics`; Hermes apps now read their environment from `--environment` or `DOTNET_ENVIRONMENT` instead of always running as Production; `ConfigureWindow` calls add up instead of replacing each other
- `PluginState.StateChanged` can be raised off the UI thread (0.23.0), so a handler that renders must call `InvokeAsync(StateHasChanged)`
- A `ComponentConsumer` subclass that declares its own `DisposeAsync` must call `base.DisposeAsync()` (0.22.0)
- A group command's `Command` must be an executable, not a shell builtin or compound line (0.22.0)

### Notes

- Every app, 0.23.x included: a direct `MudBlazor` reference must be at least 9.14.0, and a direct `Mythetech.Hermes` or `Mythetech.Hermes.Blazor` reference at least 1.5.0, or restore fails with NU1605 (package downgrade). Removing the direct reference also works
- All four packages move to `0.24.0`: `Mythetech.Framework` from 0.23.4, `Mythetech.Framework.Desktop` from 0.23.3, `Mythetech.Framework.WebAssembly` from 0.23.1 and `Mythetech.Framework.AI.Generator` from 0.22.0

## [0.23.5] - 2026-11-29

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.5.0, from 1.4.8. See the Hermes changelog for the full list
  - Hermes apps read their environment from `--environment` on the command line, then `DOTNET_ENVIRONMENT`. They always ran as Production before, so an app started with `DOTNET_ENVIRONMENT` set, as launch profiles usually do, now loads `appsettings.Development.json` and reports `IsDevelopment()`
  - `ConfigureWindow` calls add up in order, so a later call overrides only the options it sets. Each call used to replace the one before it
  - `UseProductionDefaults()` turns off dev tools and the context menu after all window configuration, wherever it is called
  - Hermes's smoke mode types moved from `Hermes.Blazor.Diagnostics` to `Hermes.Diagnostics`, in the new `Mythetech.Hermes.Hosting` package that `Mythetech.Hermes.Blazor` depends on. Apps that register their own smoke checks or gates replace `using Hermes.Blazor.Diagnostics;` with `using Hermes.Diagnostics;`

### Notes

- Apps that reference `Mythetech.Hermes` or `Mythetech.Hermes.Blazor` directly must remove those references, or move them to at least 1.5.0. A lower direct version than the one `Mythetech.Framework.Desktop` depends on fails restore with NU1605 (package downgrade)
- Only `Mythetech.Framework.Desktop` moves, to `0.23.3`. `Mythetech.Framework` stays at `0.23.4`, `Mythetech.Framework.WebAssembly` at `0.23.1` and `Mythetech.Framework.AI.Generator` at `0.22.0`

## [0.23.4] - 2026-11-28

### Fixed

- `MtNavLink` matches the current location as ASP.NET's `NavLink` does on .NET 10. A link with `NavLinkMatch.All` is active when the location has a query string or fragment, and a link with `NavLinkMatch.Prefix` is active below its path when the next character is `?` or `#` as well as `/`. Before, a query string or fragment always left the link inactive
- `MtIconButton` passes attributes it doesn't declare, such as `aria-label` and `data-testid`, to its button. Before, it dropped them
- An `MtIconButton` with a `Tooltip` and no `aria-label` uses the tooltip as its accessible name, so a screen reader announces it. Before, the button had no name

### Notes

- `Mythetech.Framework` moves to `0.23.4`. `Mythetech.Framework.Desktop` stays at `0.23.2`, `Mythetech.Framework.WebAssembly` at `0.23.1` and `Mythetech.Framework.AI.Generator` at `0.22.0`

## [0.23.3] - 2026-11-26

### Added

- `McpServerOptions.HttpTokenFilePath` makes the HTTP MCP transport require a bearer token. The token is generated on first start and kept in that file, readable and writable by its owner only on macOS and Linux. Every request but a CORS preflight must send it as `Authorization: Bearer`, and one that doesn't gets a 401. `McpServerState.HttpBearerToken` returns it, the MCP info dialog says where it is stored, and adding the server to Claude Code from the MCP menu passes it as a header, removing an existing entry of the same name first. With the option unset, the default, the transport accepts requests without a token as before

### Fixed

- On macOS and Linux, a shell command's environment variables reach it through the process environment instead of being written into the shell's `-c` command line, where any process could read them
- On macOS and Linux, a process group a `ShellCommand.OwnProcessGroup` command leads now ends when the app's process does, a crash or a SIGKILL included, as it already did on Windows through its job object. It used to keep running: on macOS the whole group, and on Linux everything in it but the leader. A watchdog shell outside the app's process tree, started with the first group command, kills every group still running once the app's end of a pipe it reads closes. Disposing an `IShellProcess` strikes its group off the watchdog's list, and groups that have emptied are struck off every 10 seconds, so a reused group id is never signalled
- A class of `[FeatureFlag]` properties with no `[Setting]` now shows in the settings panel, is saved, loaded and committed with Done, and is reverted by Cancel. Before, none of that happened, so its flags couldn't be turned on

### Notes

- `Mythetech.Framework` moves to `0.23.3` and `Mythetech.Framework.Desktop` to `0.23.2`. `Mythetech.Framework.WebAssembly` stays at `0.23.1` and `Mythetech.Framework.AI.Generator` at `0.22.0`

## [0.23.2] - 2026-11-22

### Added

- `SimpleTabs.ListClass` sets the CSS class of the list in the overflow menu that `SimpleTabs` shows in compact mode. It defaults to `pa-1`
- `MtTextField.StartContent` and `EndContent` render content inside the field's frame: `StartContent` after the start adornment and before the input, and `EndContent` after the clear button and before the end adornment, as the Storybook's find field does with its match count and options

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.4.8, from 1.4.5. See the Hermes changelog for the full list
  - Only the top frame of a window can reach the host, on every platform. A cross-origin iframe can no longer post messages into Blazor, start a window drag or report a drop; Hermes's `SECURITY.md` describes what each platform guarantees
  - On Windows, a handler registered for `http` or `https` sees only requests for `localhost` on the default port, so a cross-origin iframe, such as one on a loopback server, loads from its own server instead of getting a 404. Responses the app serves allow only the app's own origin instead of `*`
  - On Linux and Windows, a second instance on 1.4.8 cannot forward its arguments to a running first instance built on an earlier version, because the pipe names differ
- `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` 0.23.1 are the first of those packages on NuGet to target `net10.0` as well as `net11.0`. Their 0.23.0 packages were built before the change the 0.23.0 notes describe, and target `net11.0` only

### Fixed

- `MtTextField` keeps every key typed into it on Blazor Server. It wrote its text back to the browser after each keystroke, and on Blazor Server that write can arrive after the next key, which it then took out, as when typing quickly into a search field. The field binds its text with `@bind`, so Blazor takes the text from the browser and sends none back
- A command `ShellExecutor` starts no longer inherits `MSBuildExtensionsPath`, `MSBuildSDKsPath` or `MSBUILD_EXE_PATH`, which the dotnet CLI sets in an app it starts with `dotnet run` or `dotnet test`. Inherited, they made every `dotnet` the command ran load that SDK's targets, so building, running or testing a repository pinned to another SDK failed with `MSB4062`. An app launched any other way never has them, and a command that sets one in its own `EnvironmentVariables` keeps its value

### Notes

- Apps that reference `Mythetech.Hermes` or `Mythetech.Hermes.Blazor` directly must remove those references, or move them to at least 1.4.8. A lower direct version than the one `Mythetech.Framework.Desktop` depends on fails restore with NU1605 (package downgrade)
- `Mythetech.Framework` moves to `0.23.2`, and `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` to `0.23.1`. `Mythetech.Framework.AI.Generator` is unchanged and stays at `0.22.0`

## [0.23.1] - 2026-11-10

### Fixed

- `IKeyBindingService.SetBindingAsync` and `ReassignAsync` refuse a shortcut reserved in the action's scope. They assigned it, so only the shortcuts editor kept reserved shortcuts off an action. A refused assignment changes nothing and logs a warning, as an unknown action ID already did
- A saved shortcut that is reserved in its action's scope no longer applies, such as one saved before it was reserved or edited into the settings by hand. The action takes its default and isn't shown as customized, and the saved value stays until the action is assigned or reset
- `MtTextField`, `MtNumericField` and `MtSelect` take their corner radius from the theme's `DefaultBorderRadius`, as MudBlazor's outlined inputs do, instead of a fixed 8px. With a radius of `0.5em` they look about the same as before; with `0.25em` or MudBlazor's default of 4px, their corners are smaller. `MtSelect`'s list items take half the theme's radius instead of a fixed 4px
- `MtNavLink`, `MtKbd`, the command palette's rows, and the settings dialog's navigation items, controls, search matches and scrollbar also take their corner radius from the theme, instead of fixed values from 3px to 8px. In a theme with a radius of `0.5em` they look about the same as before

### Notes

- Only `Mythetech.Framework` moves to `0.23.1`. `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` stay at `0.23.0`, and `Mythetech.Framework.AI.Generator` stays at `0.22.0`

## [0.23.0] - 2026-11-09

### Added

- Key bindings have a scope. `KeyBindingScope.Global` is the default and behaves as before. `KeyBindingScope.Editor` lists an action and lets the user rebind it, but `MtKeyBindings` never registers a hotkey for it, so an editor can handle its own shortcuts (find next, go to line)
  - `KeyBindingBuilder.Add` takes an optional `scope`, `KeyBindingDefinition` an optional trailing `Scope`, and `ResolvedKeyBinding` exposes `Scope`
  - This is binary-breaking even though the new parameters are optional: code built against 0.22.x, including plugins, must be recompiled. The `KeyBindingDefinition` constructor and `Deconstruct`, and `KeyBindingBuilder.Add`, changed signature, and anything that implements `IKeyBindingService` must add the new `GetAll(KeyBindingScope)` member
  - `IKeyBindingService.GetAll(KeyBindingScope)` returns the actions in one scope
  - `TryFindConflict` and `ReassignAsync` only consider actions in the same scope, so an editor action can share a key with a global one
- Reserved shortcuts. `KeyBindingBuilder.Reserve(scope, bindings)` declares shortcuts the user can't assign to any action in that scope, such as the keys an editor handles itself. The shortcuts editor refuses a reserved shortcut and says it is reserved
  - `IKeyBindingRegistry.GetReserved(KeyBindingScope)` and `IKeyBindingService.GetReserved(KeyBindingScope)` return them, `KeyBindingRegistrationOptions.Reserved` holds them, and `MtKeyBindingRecorder.Reserved` takes the list a recorder refuses
  - Anything that implements `IKeyBindingRegistry` or `IKeyBindingService` must add `GetReserved`
- `UserAgentPlatformDetector`, registered with `AddUserAgentPlatformDetector()`, is a platform detector for Blazor Server, so shortcut labels show Cmd on a Mac. Server hosts had none, so the labels always showed Ctrl
  - It is scoped, so each circuit reports its own browser's platform
  - A circuit can't read its HTTP request, so the host reads the `User-Agent` header in `App.razor` from the cascading `HttpContext`, passes it to its interactive root component as a parameter, and the root calls `SetUserAgent` in `OnInitialized`
  - Desktop and WebAssembly hosts keep their own detectors and don't call it
- `IPluginInstaller`, which `AddPluginFramework` registers as scoped, installs and upgrades plugins. `InstallFromUrlAsync` downloads a package, `InstallFromStreamAsync` installs a zip or a bare DLL, and `ImportFromFileAsync` loads a DLL in place for the current session. Each returns a `PluginInstallResult` with `Succeeded`, the loaded `Plugins`, and a `Message` written for the user, such as `Updated {Name} to {Version}.`, `Couldn't update {Name}. Version {Version} is still installed.` when nothing in an upgrade loads, or `Couldn't load a plugin from that package.`, never exception text
  - `PluginManagementDialog`, `DefaultPluginUrlLoadDialog` and the import item in `StandardPluginMenu` install through it
- Upgrading a plugin no longer needs a restart. Each install goes into a new `install-{timestamp}` folder under the plugin's folder, the new version replaces the loaded one in the running app, and the previous folder gets a `.removed` marker. At startup, marked folders and all but the newest `install-*` folder are deleted, and only the newest loads. `PluginInstallLayout` and `PluginPackageExtractor` hold the folder layout and the zip extraction, with its zip-slip guard
  - A folder is marked while it's written and unmarked once its plugin loads, so an install interrupted by a crash or a bad package leaves the previous version in place. An unmarked install folder without a DLL is deleted, not loaded
  - Plugins installed before this layout, with their DLLs at the top of their folder, keep loading, and upgrading one marks the old folder for removal
- `PluginState.ReplacePluginAsync` registers a plugin whatever its version, replacing any plugin with the same ID at its place in the list and keeping its enabled state. `UnregisterPluginAsync` removes a registration without touching its files or stored data. `GetPluginForComponent` finds the plugin that owns a menu or panel component type, and `ResolvePluginDirectory` returns the plugin directory or its default
- Local plugins, for plugin development on desktop. With `PluginSettings.LocalPluginsEnabled` (**Enable Local Plugins**, in the Advanced group) on, the Installed tab of `PluginManagementDialog` offers **Add local plugin…**, which loads a plugin from its build output and reloads it in the running app on every rebuild
  - `ILocalPluginService` is the API. `AddDesktopServices` registers the desktop implementation through `AddLocalPluginService()`, and other hosts get one whose `IsAvailable` is `false`
  - The app loads a copy of the build output, kept per app under `mythetech-local-plugins` in the temp folder, so the build can still overwrite its files
  - A local plugin with the ID of an installed plugin runs in its place, and removing it loads the installed one back. Stored data is keyed by plugin ID, so it survives reloads
  - Removing a local plugin through `PluginState.RemovePluginAsync`, as the Delete item in `StandardPluginMenu` does, stops tracking it and keeps its stored data, the same as `ILocalPluginService.RemoveAsync`
  - A file that doesn't load shows `Couldn't load a plugin from that file.`
  - Paths are saved to `local-plugins.json` in the plugin directory and load again at startup while the setting is on
  - `AddLocalPluginButton` is the picker button on its own. It's the only part that needs `IFileOpenService`, so the dialog still renders in a host without one
  - `PluginInfo.IsLocal` is `true` for a plugin loaded this way, and the dialog shows a **Local** badge for it
- `StaticWebAssetsManifest` reads a build's `{assembly}.staticwebassets.runtime.json`, so `DesktopPluginAssetLoader` finds a local plugin's `_content/` assets in the project's `wwwroot` and its packages. When a plugin reloads, its stylesheets are removed and injected again
- Plugins can import ES modules. `PluginComponentBase.ImportModuleAsync(path)` returns an `IJSObjectReference` for a module inside the plugin, given relative to its `wwwroot` or as `_content/{Package}/...`, and the caller disposes it. `IPluginModuleLoader`, available as `PluginContext.ModuleLoader`, is the service behind it
  - On desktop, `DesktopPluginModuleLoader` reads the file and imports it from a Blob URL, so a module must be a single file: a module imported this way can't resolve relative `import` statements. Each call returns a new module instance, which is also how a reloaded local plugin gets its new code. `AddDesktopServices` registers it through `AddDesktopModuleLoader()`
  - Elsewhere, `WebPluginModuleLoader` imports `./_content/{assembly}/{path}`
  - The Framework's helper module, `js/plugin-modules.js`, is plain JavaScript rather than TypeScript, since the Framework has no TypeScript build
- `IPluginManifest.IsDeprecated` and `RegistryPluginEntry.IsDeprecated` (`isDeprecated` in the registry JSON). A deprecated plugin is no longer listed in the Available tab, and an installed plugin shows a **Deprecated** badge when its manifest or its registry entry is deprecated. `RegistryPluginFilter.ShouldList` holds the rules for which registry entries are listed
- `PluginInfo.FrameworkVersion` is the `Mythetech.Framework` version a plugin was built against, read from its references. The plugin list shows it in a tooltip on the version, and `AboutPluginDialog` shows it in place of the minimum Framework version. A plugin built against a newer Framework than the app's still loads, with a warning in the log
- `PluginMenuItemInvoker` runs a plugin menu item's `OnClick` and contains a failure: it logs the exception, shows `{Name} couldn't complete that action.`, and returns `false`. `AddPluginFramework` registers it, and a host that renders plugin menu items itself, such as in a native menu, can call it
- `IJSObjectReference` overloads of `InvokeVoidSafeAsync`, `InvokeSafeAsync<T>`, `TryInvokeVoidAsync` and `TryInvokeAsync<T>` in `Infrastructure.Guards`, so calls into a JS module get the same guard as `IJSRuntime` calls

### Changed

- **Breaking:** `PluginContext.Services` is removed, so plugins no longer get the host's `IServiceProvider`. Use the services `PluginContext` exposes, or `[Inject]` in a plugin component
- **Breaking:** each plugin folder loads into its own collectible `PluginLoadContext`, and a plugin uses the host's copy of every assembly the host has (the shared framework, `Mythetech.Framework`, MudBlazor and the app's own dependencies), whatever version the plugin references. This includes single-file apps, whose bundled assemblies aren't listed as trusted platform assemblies. Only the plugin's own dependencies load from its folder, so two plugins can carry different versions of one
  - A folder with a `{name}.deps.json` resolves its dependencies through it, including native libraries under `runtimes/<rid>/`
  - Two plugins with the same assembly name in different folders both load, which is what lets an upgrade load beside the version it replaces
  - `PluginLoadContext`'s constructor takes the plugin's folder and an optional main assembly path, instead of the plugin DLL's path. `PluginLoader.LoadPluginsFromFolder` loads one folder
- **Breaking:** `DefaultPluginUrlLoadDialog.PluginsDirectory` is removed. The installer uses `PluginState`'s plugin directory
- **Breaking:** `DesktopPluginAssetLoader`'s constructor takes `(IJSRuntime, ILogger<DesktopPluginAssetLoader>, PluginState?)`, so it works in an app that doesn't call `AddPluginFramework`
- Installing a plugin that's already loaded replaces it at any version. Installing the same version threw `Plugin with ID '…' version … is already registered`, and the URL dialog refused a name whose folder already existed
- `IPluginManifest.MinimumFrameworkVersion` is obsolete. Nothing ever checked it; see `PluginInfo.FrameworkVersion`
- `PluginState.RemovePluginAsync` marks the plugin's folder for removal instead of deleting files its loaded assembly still uses. The folder is deleted at the next startup, and the plugin's stored data is still deleted straight away
- The plugin dialogs no longer show exception text. A registry that won't load shows `Couldn't load the plugin registry. Check your connection and try again.`, and installs show the installer's messages
- `PluginState.StateChanged` is raised off the UI thread when a local plugin reloads, so a handler that renders must call `InvokeAsync(StateHasChanged)`. A handler that throws is logged and no longer stops the other handlers or the change that raised the event
- `Mythetech.Framework` and `Mythetech.Framework.WebAssembly` target `net10.0` and `net11.0`. Each target framework takes its Microsoft packages from its own .NET major: `10.0.13` for `net10.0` and `11.0.0` for `net11.0`
  - `Mythetech.Framework.Desktop` targets both too, on Hermes 1.4.6, the first to ship `net10.0`
  - On .NET 10, `ShellCommand.OwnProcessGroup` throws `PlatformNotSupportedException`, since starting a process suspended or in a new session needs .NET 11's process APIs
  - On .NET 10, Hermes holds up `DisposeAsync()` for up to `HostOptions.ShutdownTimeout` when a component calls JavaScript while its page disposes after the window has closed. See the Hermes 1.4.6 changelog
  - `global.json` pins the .NET 11 GA SDK, `11.0.100`, in place of RC1, and the Storybook and WebAssembly sample take the `11.0.0` packages
- Building the core package against .NET 11's Components turns on the `BL0012` and `BL0016` analyzers for it. The `StateHasChanged` calls `BL0012` flagged are removed, and JS interop calls go through the guarded methods
  - `Mythetech.Framework.WebAssembly` suppresses `BL0016`: WebAssembly interop is in-process and cannot disconnect
- `IPluginModuleLoader.ImportAsync` and `PluginComponentBase.ImportModuleAsync` document the `JSDisconnectedException` they throw when the runtime is gone, since there is no module to return

### Fixed

- `MtTextField` no longer overwrites what the user is typing. It replaced its text with `Value` on every parameter set, so a parent render that hadn't caught up with the typing, which is common on Blazor Server, dropped keystrokes. It now takes `Value` only when the parent changes it, and not when the parent echoes the value the field just sent, so typing `1.` into a numeric field keeps the dot
- `MtTextField.SelectAsync` selects the field's text. It only focused the field before
- `MtKeyBindingRecorder` refuses Shift with any key but a function key, as it already refused a key with no modifier. A shortcut such as Shift+A or Shift+ArrowDown blocks that key's normal action across the app, so it would stop a capital being typed or a selection being extended. The recorder's message now reads "Add Ctrl or Alt to use this key"
- Framework.WebAssembly's `AddWebAssemblySettingsStorage` and `AddPluginStateProvider`, and the `AddLocalStorageSettingsStorage` and `AddLocalStoragePluginStateProvider` methods they call, register their services as singletons. The Framework resolves both from the root provider, which scope validation rejects for a scoped service, so in Development every settings change failed to publish
- Plugin panels in `AppContextDrawer` render inside `PluginGuard`, so a panel that throws shows `Plugin Error` and the drawer's other panels keep rendering. `PluginGuard` also shows its error view on the first render that fails, which before needed another render of the host
- `AppContextDrawer` gives each panel its own components. Panels an app builds in a loop, such as Siren's plugin panels, shared one set, so a panel opened after a failed one showed the failed panel's error, and any state in a panel's components carried over to the next
- `PluginGuard`'s **Reload** shows the error again when the panel still throws. It left the panel blank
- A plugin menu item whose `OnClick` throws no longer escapes `PluginMenuHost` or `PluginMenuItemsRenderer`. They call `PluginMenuItemInvoker`
- `UsePluginFramework` gives `PluginState` the app's logger. Nothing set one, so `PluginState`'s own warnings, such as a failed delete of a removed plugin's data, were dropped
- `AddMessageBus` no longer registers the plugin framework's consumers. In an app that never called `AddPluginFramework`, it registered `PluginSettingsConsumer`, so building the service provider with `ValidateOnBuild` failed for want of `PluginState`
- `JsPluginAssetLoader` marked plugin assets as loaded even when the injecting JS call never reached the browser, so an asset lost to a teardown race was never retried. The bookkeeping is now conditional on the call succeeding, as in `DesktopPluginAssetLoader`
- `MtCopyButton`, `HorizontalVirtualizer`, `VirtualizeGrid` and `SettingsPanel` no longer throw when a JS call races a torn-down WebView or a dropped circuit

### Notes

- `Mythetech.Framework`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` move to `0.23.0`. `Mythetech.Framework.AI.Generator` stays at `0.22.0`

## [0.22.2] - 2026-11-03

### Changed

- `ShellExecutor` reads the login environment once per process instead of once per command. On macOS and Linux a command with `UseShell` (the default) sourced the user's profile before it ran (`path_helper`, `brew shellenv`, `~/.zprofile` and `~/.zshrc` on macOS; `/etc/profile`, `~/.profile` and `~/.bashrc` on Linux), which took about 570ms per command with a typical `.zshrc`. The first shell command now runs the profile once and records the variables it sets, and every later command starts a plain `zsh -c` or `bash -c` with those variables, at about 35ms per command
  - Commands that start at the same time share one run of the profile, and so does every `ShellExecutor` instance in the process
  - A profile edit takes effect when the app restarts
  - Functions and aliases the profile defines, such as `nvm use` or `conda activate`, are no longer available to a command. Tools the profile puts on `PATH` still are
  - A tool that sets its environment for the current directory when the profile is sourced, such as `mise activate` or direnv, now sets it for the home directory instead of the command's working directory
  - If the profile exits before printing its environment, or takes longer than 10 seconds, a warning is logged and each command sources the profile itself, as before. The profile is not tried again
  - A command's `EnvironmentVariables` still override what the profile sets
  - Commands with `UseShell` set to `false`, and every command on Windows, never run the profile

### Fixed

- `ShellProcess` keeps the lines a process prints before anything subscribes to `OutputReceived` or `ErrorReceived`, up to 1,000 per stream, and gives them to the first handler that subscribes. `StartProcessAsync` starts the process before it returns, so a command that printed straight away could lose its first lines before the caller subscribed. The profile sourced before each shell command used to hide this; without it, it happens far more often

### Notes

- Only `Mythetech.Framework.Desktop` moves to `0.22.2`. `Mythetech.Framework` stays at `0.22.1`, and `Mythetech.Framework.WebAssembly` and `Mythetech.Framework.AI.Generator` stay at `0.22.0`

## [0.22.1] - 2026-10-31

### Added

- `SimpleTabs.KeepPanelsAlive` keeps every tab's content rendered and hides the inactive ones, so a tab keeps its component state, such as an expanded tree or a scroll position, when another tab is selected. It defaults to `false`, which renders only the active tab as before
- `SimpleTabs.Gutters` turns off the horizontal padding around the tab content, for a tab group inside a panel that already pads its content. It defaults to `true`

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.4.5, from 1.4.4. See the Hermes changelog for the full list
  - `HermesBlazorAppBuilder.MapRequestHandler` serves a path under the app's own origin from app code, so the page can load content the app produces, such as images from disk, by URL instead of receiving it through Blazor as data URIs
  - On macOS and Linux, the stream a custom scheme handler returns is disposed once it has been read. A handler that returned a `FileStream` kept the file open until the stream was finalized

### Notes

- Apps that reference `Mythetech.Hermes` or `Mythetech.Hermes.Blazor` directly must remove those references, or move them to at least 1.4.5. A lower direct version than the one `Mythetech.Framework.Desktop` depends on fails restore with NU1605 (package downgrade)
- `Mythetech.Framework` and `Mythetech.Framework.Desktop` move to `0.22.1`. `Mythetech.Framework.WebAssembly` and `Mythetech.Framework.AI.Generator` are unchanged and stay at `0.22.0`
- The `Mythetech.Framework.Desktop` 0.22.1 package was published before `Mythetech.Framework` 0.22.1 and depends on 0.22.0, so an app that uses the new `SimpleTabs` parameters references `Mythetech.Framework` 0.22.1 directly

## [0.22.0] - 2026-10-17

### Changed

- `Mythetech.Framework` moves to `MudBlazor` 9.11.0, from 9.3.0. Every MudBlazor component does less work: each one allocates about 600 bytes less (#13711), the localizer is cached instead of rebuilt per component (#13712), and `MudText`, `MudStack`, buttons, `MudListItem`, `MudMenuItem` and `MudChip` render their element directly instead of through a child `MudElement`. `MudSelect` builds its options once per open instead of on every render (#13851). See the MudBlazor release notes for the full list
  - A menu item's `OnClick` now finishes before its menu closes (#13374). `StandardPluginMenu` closes its menu before it shows the plugin file picker or the delete confirmation, and the row menu in `PluginManagementDialog` closes before its delete confirmation. A plugin menu item whose `OnClick` waits on the user keeps the menu open until it returns
  - `MudNumericField` no longer steps its value on mouse wheel (#13405), so `IntSettingEditor` and `DoubleSettingEditor` no longer do either
  - A `MudMenu` closing during navigation no longer throws a JS interop error on WebView (#13317)
- `Microsoft.AspNetCore.Components`, `Microsoft.AspNetCore.Components.WebAssembly`, `Microsoft.Extensions.Http`, `Microsoft.Data.Sqlite` and `Microsoft.Extensions.Logging.Console` move to 10.0.13, from 10.0.12. 10.0.13 is a security release; see the .NET 10.0.13 release notes
- `Mythetech.Framework.WebAssembly` pins `MessagePack` 3.1.12, from 3.1.8, for three advisories patched since 3.1.8: GHSA-qhrr-8q5h-9q3h, GHSA-fx6j-x9m5-vmrf and GHSA-7rj2-5w9w-r9jx. `SqliteWasmBlazor` still depends on 3.1.8 in 0.9.4-pre, so the pin stays
- The desktop settings and plugin state stores read on the thread pool. `LiteDbSettingsStorage` and `SqliteSettingsStorage` did all their work synchronously and returned a finished task, and apps load settings from a layout's `OnAfterRenderAsync`, so opening the database and reading every settings entry ran on the UI thread at startup. `LoadSettingsAsync`, `LoadAllSettingsAsync` and the storage probe now run on the thread pool, and so does `LoadDisabledPluginsAsync` in `LiteDbPluginStateProvider` and `SqlitePluginStateProvider`
  - Saves still run on the caller, so two quick saves of the same settings are written in the order they were made
- `PluginState.InitializePluginsAsync` loads the plugin directory on the thread pool. Loading opens every DLL in the plugin directory and its subdirectories and scans their types, which ran on the UI thread when an app called it from `OnAfterRenderAsync`. Registering the loaded plugins still runs back on the caller's synchronization context, such as the UI thread
- `PluginLoader` lists the loaded assemblies once per scan instead of once per DLL, and reads each assembly's types once instead of three times
- `NativeSecretManager` calls the macOS keychain, the Windows credential store and libsecret on the thread pool. These calls block, and a keychain access prompt blocks until the user answers it, which froze the window
- `DisabledPluginConsumerFilter` no longer allocates. It runs for every consumer on every publish in an app that calls `AddPluginFramework`, and each call locked `PluginState`, copied its plugin list and ran a LINQ query over it
- `PluginState.Plugins` returns a snapshot that is replaced when a plugin is added or removed, instead of copying the list under a lock on every read
- `ComponentConsumer` no longer creates a `CancellationTokenSource` for each message. Nothing cancelled it, and `Consume` now receives `CancellationToken.None`
- `MtKeyBindings` passes each `MudHotkey` the same modifier list on every render. `MudHotkey` registers its hotkey again over JS interop whenever `KeyModifiers` changes by reference, and pressing any shortcut re-renders `MtKeyBindings`, so every press registered every shortcut again, twice per shortcut on macOS
- `DesktopPluginAssetLoader.LoadPluginAssetsAsync` skips assets it has already injected. Each plugin component calls it on first render, and every call read each asset file, base64-encoded it and sent it to the WebView again
- `HoverStack` attaches a click handler only when `OnClick` is set, so clicking a row without one no longer calls into .NET and re-renders it
- `CommandPalettePanel` selects a row on `mouseenter` instead of `mouseover`, which fired again for every element inside the row, and doesn't re-render for a key it doesn't handle, such as each character typed into the search box
- `SettingsPanel` searches 250ms after typing pauses instead of on every keystroke. It and `SettingsSectionDisplay` read setting properties from the cached property list instead of reflecting over each settings type on every render
- `VirtualizeContainer` re-renders when it is shown or hidden, not on every resize; `Virtualize` tracks its own viewport
- Startup reads each assembly's types once. `AddMessageBus`, `UseMessageBus`, `RegisterSettingsFromAssembly`, `AddMcpTools` and the MCP tool loader share one list of an assembly's types, and the bus's four registration paths share one list of its consumers and query handlers. `InMemoryMessageBus` registers them directly instead of invoking its generic `RegisterConsumerType` and `RegisterQueryHandler` through reflection, and `RegisterSettingsFromAssembly` no longer scans the assembly again when its options are resolved
- `FeatureFlagsSettingsBase` reads its flags' metadata once per type. `GetFeatureFlags`, `GetFlagValue` and `SetFlagValue` reflected over every property and ran a regex for each label on every call
- `SettingsPersister` serializes from the cached property list with the default `JsonSerializerOptions`. It created new options for every save, so System.Text.Json built its serialization metadata again each time

### Added

- `FeatureFlagsInitializationHook`, which runs `UseFeatureFlags()` at order 200, after `SettingsInitializationHook`. Register it with `AddInitializationHook<FeatureFlagsInitializationHook>()` instead of calling `UseFeatureFlags()` before `app.Run()`
  - `UseFeatureFlags()` raises `FeatureFlagStateChanged` once the flags are registered, so flag-gated UI that rendered before it ran, as it does when the hook runs after the first render, shows the loaded values
- `ComponentConsumer` and its two, three and four message variants have `protected virtual ValueTask DisposeAsyncCore()`, which `DisposeAsync` calls after the component unsubscribes. A subclass that cleans up in it can't forget to unsubscribe
- `ShellCommand.OwnProcessGroup` (and `WithOwnProcessGroup()`) starts a command as the leader of its own process group, a new session on Unix and a kill-on-close job object on Windows, so everything it starts can be stopped as one
  - `ExecuteAsync` and `ExecuteStreamingAsync` don't wait for something the command started that still holds its output: once the command itself exits, the call stops its group as `StopAsync` does, with a grace of 2 seconds after each signal, and drains the remaining output for up to 1 second before it returns, so nothing it started is left running. A timeout or cancellation stops the group the same way before the call throws, so on Unix a cancelled or timed-out group command can take about 5 seconds to throw: two graces, SIGKILL, and up to 1 second of drain
  - `ExecuteStreamingAsync` unsubscribes its callbacks before it returns or throws, so a process that left the group and still holds the output does not reach them afterwards
  - For a process that owns its group, `Kill` also kills the group (or terminates the job), and `DisposeAsync` stops the whole group, as `StopAsync` does, with a 3 second grace
- `IShellProcess.StartedAt` is the process's start time as the OS records it, in UTC, read when it starts; precision varies by OS, so compare it with a tolerance
- `IShellProcess.OwnsProcessGroup` says whether the process leads its own group; on Windows it is false when no job object could be made, and the process then runs without one
- `IShellProcess.StopAsync(grace)` stops a process: for a group, SIGINT, SIGTERM and then SIGKILL to the whole group on Unix, waiting up to `grace` after each, or on Windows a wait of up to `grace` for the process and then the job's termination, even after the process itself has exited; for a Windows group command that got no job, a wait of up to `grace` and then a tree kill, with no interrupt; without a group, an interrupt, a wait and a tree kill
  - Before signalling a group whose leader has exited, it checks that no process with another start time has taken the leader's pid, so a reused group id is never signalled

### Fixed

- `AppContextDrawer` handles `ActivatePanel` on the renderer's dispatcher. The bus can deliver it from any thread, and one published from a background thread threw "The current thread is not associated with the Dispatcher" and left the panel closed
- A query handler that replaces an earlier one for the same message type takes effect after a query was already sent. The bus kept the handler it cached on the first query
- A consumer registered after its message type was first published receives later messages. The bus cached each message type's consumers on its first publish, an empty list included, and registering a consumer didn't clear the cache
- `DisabledPluginConsumerFilter` blocks a disabled plugin's `ComponentConsumer<T1, T2>`, `<T1, T2, T3>` and `<T1, T2, T3, T4>` components. Each message type is subscribed through an adapter defined in `Mythetech.Framework`, so the filter looked up the Framework's assembly instead of the plugin's and let them through
- `DynamicSettingControl` sizes the editors it hosts. Its rules for text fields, selects, numeric fields and sliders were scoped to the row component, and the editors render those elements, so none of them applied and a text field shrank to its natural width, cutting off a value like a font stack. They now reach the editors through `::deep`, and a text field beside its label is 320px wide (full width when `Stacked`). The slider value uses tabular digits instead of the browser's `monospace` font
- `SettingsPanel` highlights the section at the top when it opens. Its first check reported the first settings domain whatever was on screen, so a section added through `NavPrefix` and `ContentPrefix`, which sits above the domains, showed the domain beneath it as active

### Notes

- Don't block on `LoadPersistedSettingsAsync()`, `UseFeatureFlags()`, `PluginState.InitializePluginsAsync()` or `PluginState.LoadStateAsync()` with `.GetAwaiter().GetResult()` after `Build()` in a Hermes app. They now finish on the thread pool and resume on the UI thread's synchronization context, which Hermes installs in `Build()` but only runs from `app.Run()`, so the blocked UI thread never lets them finish. Run them from initialization hooks instead
- A `ComponentConsumer` subclass that re-declares `@implements IAsyncDisposable` with its own `public new ValueTask DisposeAsync()` must still call `base.DisposeAsync()`. Blazor calls the subclass's method, so without the base call the component stays subscribed: it, and the tree it holds, stay in memory and keep handling messages. Moving the cleanup into `DisposeAsyncCore` avoids that
- Apps that reference `MudBlazor` directly must remove that reference, or move it to at least 9.11.0. A lower direct version than the one `Mythetech.Framework` depends on fails restore with NU1605 (package downgrade)
- In `MudBlazor.Markdown` 9.10, `MudMarkdownStyling.CodeBlock.Theme` is obsolete and has no effect. Code block colors come from `MudMarkdownThemeProvider` in place of `MudThemeProvider`, with `MudMarkdownPaletteLight` and `MudMarkdownPaletteDark` as the theme's palettes
- `StartedAt`, `OwnsProcessGroup` and `StopAsync` have default implementations on `IShellProcess`, so existing implementers still compile. The defaults read the start time from the OS by `ProcessId`, return false, and interrupt, wait and kill the process tree
- The login shell wrapper `exec`s a group command, so the group's leader is the command and not the shell. A group command's `Command` must therefore be an executable, never a shell builtin or a compound line, and this applies to the `Arguments` string form too
- On Linux a group command also sets `ProcessStartInfo.KillOnParentExit` (PR_SET_PDEATHSIG), so the command itself is killed when the app exits. PR_SET_PDEATHSIG fires when the forking thread exits, but .NET 11 forks every such child from one dedicated thread that lives as long as the app, so a thread-pool thread that started the command can exit safely. It covers the leader only, not what the leader starts
  - On Linux a group command is therefore started by a real `fork()` on that one runtime thread, which is how .NET implements `KillOnParentExit`, so group starts are serialised and each costs a full fork
- `IShellProcess.Exited` is unchanged, and a test now pins it: it fires when the command itself exits, without waiting for a process it started to close stdout or stderr. `WaitForExitAsync` on a group process still waits for every descendant holding stdout or stderr, so a caller that needs the leader's exit uses `Exited` and then `StopAsync`
- All four packages move to `0.22.0`, a minor version because `IShellProcess` and `ShellCommand` gain members. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.9] - 2026-10-14

### Changed

- `Mythetech.Framework.Desktop` moves to `Velopack` 1.2.161, from 0.0.1298. In 0.0.1298 every scan of the local packages directory computed SHA1 and SHA256 of each `.nupkg` in it, which took about 600ms per scan with a 250MB package. `VelopackApp.Run()` scans twice and an update check once, so an installed app spent about 1.8s of each launch on the UI thread hashing its own package. 1.2.x reads the packages without hashing them
  - The public API the framework uses is unchanged. `UpdateManager.CurrentVersion` and `VelopackAsset.Version` are now `Velopack.SemanticVersion` instead of `NuGet.Versioning.SemanticVersion`, and Velopack no longer brings in `NuGet.Versioning`
- `VelopackUpdateService.CheckForUpdatesAsync` runs Velopack's check on the thread pool. Velopack reads the packages directory and its staged user id synchronously before its first await, and `CheckForUpdatesOnStartupAsync` is called from a layout's `OnAfterRenderAsync`, so that work ran on the UI thread. The update messages are published as before
- `SettingsModelChanged` and `SettingsModelChanged<T>` have a `LoadedFromStorage` property, true when `ApplyPersistedSettingsAsync` publishes the values it just read from storage. It defaults to false, so `new SettingsModelChanged(settings)` still means a change, and `GenericSettingsModelConverter` copies it onto the typed event

### Fixed

- Each message bus consumer runs once per message when its assembly is registered twice. `UseSettingsFramework()` registers the framework's consumers and `UseMessageBus(..., typeof(IConsumer<>).Assembly)` registered them again, so every framework consumer ran twice: each settings domain was saved twice on load and every typed `SettingsModelChanged<T>` consumer ran twice. Registering the same consumer type for the same message type again now does nothing
- Loading settings at startup no longer writes them straight back to storage. `SettingsPersister` skips an event whose `LoadedFromStorage` is true; consumers that apply settings still receive it

### Notes

- Apps that reference `Velopack` directly must remove that reference, and its central version pin, or move both to at least 1.2.161. A lower direct version than the one `Mythetech.Framework.Desktop` depends on fails restore with NU1605 (package downgrade), which C# projects treat as an error by default
- Apps that used `NuGet.Versioning` types without referencing the package got it through Velopack, and now need their own reference
- Pack releases with `vpk` 1.2.161 or later. On Windows, `vpk pack` logs an error when the app's Velopack library is newer than `vpk`
- All four packages move to `0.21.9`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.8] - 2026-10-12

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.4.4, from 1.4.1. See the Hermes changelog for the full list
  - 1.4.4: `app.DisposeAsync()` after `Run()` no longer hangs when a page service finishes disposing on another thread, as MudBlazor's popover service does. With 1.4.3 a MudBlazor app that disposes after `Run()` stayed alive with no window on macOS
  - 1.4.3: `HermesTitleBar` publishes its height as `--hermes-titlebar-height`, which the dialog fix below reads, and on macOS a key press the page leaves unhandled no longer beeps
  - 1.4.2: closing the window or quitting on macOS, and closing from the title bar on Linux, now returns from `Run()`, so hosted services stop and the code after it runs. The message loop ends when the window passed to `WaitForClose()` closes, on every platform

### Fixed

- A dialog that opens at the top of the window, like the command palette, no longer has its top edge under a Hermes title bar. The bar is fixed and drawn above dialogs, and MudBlazor opens a top dialog 32px down, which is less than the height apps give the bar. `mythetech.css` now starts `TopCenter`, `TopLeft` and `TopRight` dialogs below the bar and takes the bar's height off their maximum height
  - The height comes from `--hermes-titlebar-height`. In the browser, or in a window with a native title bar, the variable is unset and nothing changes
  - Centered and bottom dialogs do not move

### Notes

- All four packages move to `0.21.8`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.7] - 2026-10-11

### Fixed

- An `ActivatePanel` message shows its panel whenever that panel is not on screen. The drawer skipped every panel whose rail item was lit, so the message did nothing in two cases where the panel was not showing
  - The app had collapsed the drawer itself, through a bound `IsOpen`, with the panel still active. The message now opens the drawer on that panel
  - The item was lit for its page (`RoutePrefix`). The message now opens the item's panel, or switches the open drawer to it, as a click on the item does
- A panel that is already on screen is left as it is, as before, so the message never closes the drawer

### Notes

- All four packages move to `0.21.7`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.6] - 2026-10-11

### Added

- `AppContextDrawer` can be restyled by parameter, for apps whose panels pad themselves or whose rail looks different. Every default renders what 0.21.5 rendered
  - `ContentClass` (default `pa-4`) and `ContentSpacing` (default 3): the padding around the panel and the gap under its header
  - `HeaderClass` and `HeaderSpacing`: a class on the header row, and even spacing between its icon, title and close button. `HeaderSpacing` is unset by default, which keeps the fixed margin after the icon
  - `EmptyContent`: replaces the "No Item Selected" message
  - `FullWidthItems`: each rail item fills the icon bar, so the active highlight spans it
  - `ItemColor` (default `Color.Surface`) and `TooltipColor` (default primary): the color of inactive rail items, and of the rail and close tooltips
- `MtIconButton.TooltipColor` (default primary): the color of the button's tooltip, which was always primary
- A "Compact Full Width Rail" story for the drawer

### Notes

- All four packages move to `0.21.6`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.5] - 2026-10-11

### Fixed

- `AppContextDrawer` no longer keeps showing a panel whose item has left the page. When the item of the open panel is removed (a deleted connection, a disabled plugin), the drawer shows its empty state and clears `ActivePanelId`, and it stays open. Before, the panel stayed on screen with no icon lit
- An `ActivatePanel` message finds its panel by the id the panel has now. The drawer used the id each item first registered with, so once a list of items rendered without `@key` had changed, the message could open another item's panel, or one that had left the page
- The drawer's own plugin panels are keyed, so disabling a plugin above the open plugin panel no longer hands that panel its neighbor's content

### Notes

- Items an app renders in a loop still need `@key`. Without it Blazor hands an item's component to its neighbor when the list changes, and the open panel can take on the neighbor's content
- All four packages move to `0.21.5`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.4] - 2026-10-11

### Fixed

- A host that uses the settings framework without the secret manager starts again when its services are validated at startup, which ASP.NET Core and Blazor WebAssembly hosts do in Development. Since 0.20.0 `AddSettingsFramework` has registered `SecretManagerSettingsConsumer`, which required `SecretManagerState`, so building the service provider threw. The storybook, the server sample and Aion's web build could not start from a Debug build. The consumer now does nothing when the secret manager is not registered

### Notes

- All four packages move to `0.21.4`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.3] - 2026-10-06

### Added

- `SettingAttribute.Stacked`: renders a setting's editor on its own full-width row beneath the label and description instead of beside them. The default row sizes the editor to its content and lets the label column shrink to nothing, so a large custom editor, such as a list or a status panel with a long message, pushed the label and description into a column one word wide. Set `Stacked = true` on those settings

### Notes

- All four packages move to `0.21.3`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.2] - 2026-10-04

### Changed

- The embedded Material Symbols Rounded font moves from Google Fonts v373 to v376. It adds 15 icons (`apps_plus`, `chat_display`, `closed_caption_display`, `display_group`, `document_share`, `edit_line`, `filter_cancel`, `filter_plus`, `function_search`, `group_eye`, `import_spark`, `markdown_convert`, `markdown_document`, `markdown_spark`, `sheets_column_swap`) and removes none. `subway` is the only existing icon whose outline changed
- `scripts/update-material-symbols.sh` is now `scripts/update-material-symbols.cs`, a file-based C# app, so the font refresh also runs on Windows: `dotnet scripts/update-material-symbols.cs`

## [0.21.1] - 2026-09-28

### Fixed

- `McpServer` handled one request at a time across every client, so a slow tool call in one agent session held up every other session on the app's MCP server, down to a `ping`. It now reads requests in one loop and handles them on a pool of workers, so calls from different clients, and pipelined calls from one client, run concurrently. Responses can arrive out of order, which JSON-RPC allows since each carries its request's id

### Added

- `McpServerOptions.MaxConcurrentRequests` (default 16): how many requests are handled at once across all clients. Set it to 1 to restore one-at-a-time handling
- `McpToolInvoker.InvokeAsync(toolName, arguments, cancellationToken)`: calls a registered tool by name with JSON arguments, without an MCP transport or the message bus, and passes the cancellation token to the tool. It checks for unknown and disabled tools, reads enum names, fills in defaults when there are no arguments, and returns exceptions as error results, exactly as MCP clients see them. `AddMcp()` registers it. It is for code that offers the app's tools some other way, such as Mythetech.Agents handing them to a chat client

### Changed

- `McpToolCallHandler` takes a `McpToolInvoker` and delegates to it, so the MCP server and direct callers share one code path. Its constructor changed, which only matters to code that constructs it by hand instead of through DI

### Notes

- Tools that were only ever called one at a time can now run concurrently with each other, as they already could with the app's own UI. A tool that changes shared state should do it through a state class that is safe to call from several threads, or the app can set `MaxConcurrentRequests` to 1
- All four packages move to `0.21.1`. `Mythetech.Framework.AI.Generator` is unchanged apart from the version, which follows `Mythetech.Framework`

## [0.21.0] - 2026-09-28

### Added

- `text-truncate` utility class: single-line truncation with an ellipsis. It includes `min-width: 0`, so it also truncates inside a flex row, where the text would otherwise overflow or wrap. Apps that define their own `text-truncate` can drop it
- `sr-only` utility class: hides content visually while screen readers still announce it. Unlike MudBlazor's `mud-typography-srOnly`, it clips the content
- `mt-hover-row`, `mt-hover-row-label` and `mt-hover-actions`: a single-line row whose actions appear on hover or keyboard focus without shifting layout. The label truncates to make room, so the row never grows taller, and the actions are always shown on touch devices. Don't put a menu activator in `mt-hover-actions`; opening the menu ends the hover and hides its anchor

- `HoverStack.Actions`: controls shown at the end of the row on hover or keyboard focus, built on the `mt-hover-*` classes. The content gives up room to them, so the row never grows
- `MythetechFrameworkIcons.ChevronRight`, `Edit`, `Folder` and `RadioButtonUnchecked`

- `[ToolRequest]`: marks a message as a request/response MCP tool, sent with `SendAsync`. It replaces `[ToolQuery]` with the same `Name`, `Description` and `ResponseType` properties, and the new name fits tools that change state as well as reads
- `ToolResult<T>` and `ToolError`: a handler's success value, or an expected failure with a code and a message. C# callers check `IsSuccess` instead of catching. When a `[ToolRequest]`'s `ResponseType` is a `ToolResult<T>`, the generated tool returns the value on success and an MCP error result (`isError: true`) with the text `code: message` on failure. Handlers can return a value or a `ToolError` directly, as both convert implicitly. Unexpected exceptions still go through `McpToolCallHandler`'s catch
- `McpToolResult.Json(value)`, a text result holding the value as camelCase JSON with enums as names, or the string itself for a string; and `McpToolResult.FromToolResult(result)`
- Generator diagnostic `MTAI001`: a `[ToolRequest]` (or `[ToolQuery]`) with no `ResponseType` is now a build error naming the type, instead of generated code that doesn't compile

### Changed

- **Breaking:** `HoverStack` is now pure CSS. It no longer tracks the pointer, so hovering never re-renders it, and its actions also appear on keyboard focus and always on touch devices. `ChildContent` is a plain `RenderFragment` and `HoverContext` is gone. No app read `IsHovering`, so migrating is:
  - Remove `Context="..."` from each `<HoverStack>`
  - Move hand-rolled hover actions (such as a `*-hover-actions` div revealed by the app's own CSS) into `<Actions>`, and delete that CSS
- **Breaking:** `HoverStack`'s `Class` and `Style` now apply to the whole row, actions included, instead of the inner `MudStack`. Row padding, backgrounds and hover styles keep working; a scoped `::deep` rule that targeted the class still matches
- `HoverStack.Wrap` defaults to `NoWrap`, so a row stays one line tall and its content truncates. Pass `Wrap="Wrap.Wrap"` for the old behavior
- Generated request tools return their response as JSON (see `McpToolResult.Json`) instead of `ToString()`, so response types no longer need to override `ToString`
- MCP input schemas describe more types. `Guid` is a `uuid` string, `DateTime` and `DateTimeOffset` are `date-time` strings, `DateOnly`, `TimeOnly` and `Uri` get the `date`, `time` and `uri` formats, enums are strings with an `enum` list of their names, and arrays and lists give their element type in `items`. Dictionaries are `object` rather than `array`, and unsigned integers are `integer`
- Tool arguments accept enum names, so the enum schema round-trips. `Guid` and date strings were already accepted
- A tool call without arguments gets the input type's defaults instead of a null input, so a tool whose parameters are all optional can be called bare
- The HTTP transport answers a request for an unknown or ended session with 404, as the MCP spec asks, which tells the client to initialize again. A request without a session ID, once any client has initialized, is still 400
- **Breaking (generator):** `AddGeneratedMcpTools()` moves from `Mythetech.Framework.AI.Generator.Generated` to `<AssemblyName>.Generated`, so two assemblies that use the generator no longer emit the same public class. Update the `using`; an app that imports two such namespaces calls one of them by its full name. `AddMcpTools(assembly)` is unaffected
- The generator reads a message's `///` summary and parameter docs even when the project doesn't set `GenerateDocumentationFile`. Before, such projects got the fallback descriptions ("Executes the X operation", "The X parameter")

### Deprecated

- `[ToolQuery]`, replaced by `[ToolRequest]`. It is `[Obsolete]` and the generator still recognizes it for this release

### Removed

- `align-items-center` utility class, which was unused and duplicated MudBlazor's `align-center`
- `HoverContext`, replaced by `HoverStack.Actions` (see Changed)

### Fixed

- The HTTP MCP transport kept a single session, so an `initialize` from a second client reset it and dropped the first client. Two Claude Code sessions against one app kept disconnecting each other. The transport now keeps a session per client: each `initialize` starts a new one, requests are checked against their own session, and `DELETE` ends only the caller's
- The HTTP transport matched responses to requests by JSON-RPC id alone, so two clients that both sent id 1 could get each other's response. Requests now get a transport-wide id, and each client sees its own id on the response
- Constructor defaults were ignored by the generator, so `int TopK = 10` arrived as 0 when the caller left it out. The generated input property now starts at the declared default, including enums, strings, `float`, `decimal` and `null`. Parameters with a default were already optional in the schema
- A `ResponseType` that isn't a named type, such as `typeof(string[])`, was dropped by the generator and produced code that didn't compile

### Notes

- All four packages move to `0.21.0`. `Mythetech.Framework.AI.Generator` jumps from `0.14.0` to match the other packages, and from now on its version shows which `Mythetech.Framework` it pairs with. Its generated code calls `McpToolResult.Json` and `McpToolResult.FromToolResult`, so it needs `Mythetech.Framework` `0.21.0` or later

## [0.20.1] - 2026-09-28

### Added

- `OnePasswordCliSecretManager` implements `ISecretWriter`. `SetSecretAsync` stores the value in the password field of the item titled with the key, creating a Password item in the default vault when none has that title and editing the existing item otherwise, so the value reads back through `GetSecretAsync`. `DeleteSecretAsync` permanently deletes the item. A missing item is `NotFound`, and signed-out, expired-session, locked and dismissed or timed-out unlock errors are `AccessDenied`
- The active secret manager survives restarts. `SecretManagerState.SetActiveManagerAsync` switches manager and saves its name in `SecretManagerSettings`, a hidden settings section that `AddSecretManagerFramework` registers. The saved manager becomes active again when it registers or when persisted settings load, whichever comes last, and a saved manager that is no longer registered leaves the first registered one active. The Secret Manager dialog's manager switch saves the choice
- `SecretManagerState.GetManager(string name)`, a case-insensitive lookup of a registered manager, for apps that record which manager holds a secret

### Fixed

- `OnePasswordCliSecretManager` started `op` by name, so it failed in a macOS app launched from Finder (or a Linux app started from a desktop launcher), whose minimal PATH has no Homebrew or `/usr/local/bin`, even with the CLI installed. It now looks for `op` on PATH first and then in the usual install locations: `/opt/homebrew/bin` and `/usr/local/bin` on macOS, `/usr/bin` and `/usr/local/bin` on Linux, and 1Password's documented `C:\Program Files\1Password CLI` on Windows. Empty and relative PATH entries are skipped, and `op` is looked up on every call, so installing it while the app runs needs no restart
- 1Password reads recognised only op's "not signed in" wording, so "You are not currently signed in", a locked 1Password app, an expired session and a dismissed or timed-out unlock prompt came back from `GetSecretAsync`, `ListSecretsAsync` and `TestConnectionAsync` as `Unknown`. Reads now map them to `AccessDenied` exactly as writes do, and an `op` that cannot be started to `ConnectionFailed`

### Security

- 1Password writes never put the secret on `op`'s command line, which other processes can read. A new item's JSON template is piped to `op item create -`, and an existing item's own JSON from `op item get`, with only the password value changed, is piped to `op item edit <id>`

### Changed

- `SecretManagerState`'s constructor takes optional `SecretManagerSettings` and `ISettingsProvider` parameters, which DI supplies. `new SecretManagerState()` still compiles and keeps the choice for the session only; code compiled against an earlier version must be recompiled
- The synchronous `SetActiveManager` overloads still switch manager for the session only. Use `SetActiveManagerAsync` to remember the choice
- `OnePasswordCliSecretManager` passes `op` its arguments as a list instead of a quoted string and reads its output as UTF-8 on every platform, which was already the default on macOS and Linux. Reads and writes share the same `AccessDenied` and `ConnectionFailed` messages

### Notes

- Remembering the choice needs the settings framework (`AddSettingsFramework`, `UseSettingsFramework` and an `ISettingsStorage`) as well as `UseSecretManager`. Hosts that load settings in `SettingsInitializationHook` get the saved manager back when that hook runs, so startup work that depends on the restored manager should run after it
- `Mythetech.Framework`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` all move to `0.20.1`

## [0.20.0] - 2026-09-27

### Added

- **Smoke checks** for Hermes smoke mode (Hermes 1.4.1). `services.AddSmokeChecks()` opts an app into the general Framework checks and returns a builder for its own: `.WithSmokeCheck<T>()` registers an `ISmokeCheck`. In a smoke run (`HERMES_SMOKE_TEST=1`) the checks run after the first render and after startup initialization, and each appears in the Hermes verdict; outside one nothing is created. `AddSmokeChecks()` can be called before or after the parts it checks
  - `framework/initialization`, for apps with an `IAsyncInitializationHost`: every initialization hook succeeded. A failure names each failed hook and its exception, which the host otherwise only logs
  - `framework/storage`, for apps with an `ISettingsStorage`: the settings store opens and can be read. The LiteDB and SQLite storages log their own failures instead of throwing, so the check probes them directly. It never writes, so a local smoke run leaves real settings untouched
  - `framework/plugins`, for apps using the plugin framework: plugin loading started at startup completed within 30 seconds. Apps that register the plugin framework without loading plugins at startup pass
- `ISmokeTestContext`, the switch for services and components: inject it to turn off side effects such as telemetry in a smoke run. `AddDesktopServices` registers one backed by Hermes smoke mode, and `AddWebAssemblyServices` and `AddSmokeChecks()` register a disabled one, so shared components can inject it on every host
- `ApplicationReady`, published on the message bus on every launch once async initialization finishes, carrying each hook's outcome. Consume it to dismiss a splash screen or start post-startup work. Apps that do not use `IAsyncInitializationHost` can publish it themselves
- `InitializationHookResult` and `IAsyncInitializationHost.Results`: each hook's name, order, duration and exception
- Desktop: in a smoke run `AddDesktopServices` connects all of this to Hermes. The checks wait for an `app-ready` gate that `ApplicationReady` completes, so an app that never runs its initialization host fails with `timed out waiting for app-ready`. Apps without an `IAsyncInitializationHost`, or without a message bus to publish `ApplicationReady` on, do not wait for it
- SampleHost.Desktop registers smoke checks and a startup hook and runs its initialization host, and PR CI smoke tests it on Windows, macOS and Linux

### Changed

- `IAsyncInitializationHost.IsInitialized` becomes true once the run has finished, not when initialization starts
- Calling `IAsyncInitializationHost.InitializeAsync` again while a run is in progress now waits for that run instead of returning at once, so `IsInitialized` is true for every caller once its await completes
- A cancelled initialization run records the hooks it skipped as cancelled, so it no longer reads as a successful run
- `AsyncInitializationHost` takes an optional `IMessageBus` to publish `ApplicationReady`
- `HasSeenPrivacyDialog()` returns true in a smoke run, so apps that check it before showing `PrivacyConsentDialog` never show the dialog there. Nothing is written to the privacy settings
- Mythetech.Framework.Desktop depends on Hermes 1.4.1

### Notes

- `IAsyncInitializationHost.Results` has a default implementation, so custom hosts keep compiling and report no results. A custom host in a smoke run must publish `ApplicationReady` itself, or the run times out on `app-ready`

## [0.19.10] - 2026-09-25

### Fixed

- WebAssembly `SaveFileAsync` closed the picked file's writable stream twice: once explicitly and again when the stream was disposed, because `WritableStream.DisposeAsync` closes the stream itself. Chromium browsers reject the second close with "Cannot close a CLOSED writable stream", so every save through the picker in Chrome and Edge wrote the file and then threw, and apps reported a failed export. The stream is now closed once, by disposal. Firefox, Safari and Desktop were not affected

## [0.19.9] - 2026-09-25

### Fixed

- `FileSystemAccessFileSaveService.SaveFileAsync` (WebAssembly) showed the save picker and returned `true` without writing anything, so exports reported success and left the user an empty file. It now writes the data through the file handle's writable stream and returns `true` only after the stream closes, or `false` when the user cancels
- On browsers without `showSaveFilePicker`, such as Firefox and Safari, WebAssembly `SaveFileAsync` threw `UnsupportedBrowserApiException`. It now falls back to a regular browser download through `file-download.js`, a module the service imports itself, so apps add no script tag. The same fallback covers Chromium refusing the picker once the click's user activation has expired
- The WebAssembly save picker always offered `.txt` files. `SaveFileAsync` now takes the accept type and MIME type from the file name's extension, with no type filter when there is none, and knows the MIME types for `xlsx`, `xls`, `sql`, `md` and `tsv`
- `HermesInteropFileSaveService.SaveFileAsync` (Desktop) filtered the save dialog to `.txt` whatever the file was. The filter now comes from the file name's extension and is named after the extension rather than the file

### Added

- `IFileSaveService.SaveFileAsync(string fileName, byte[] data)` for binary content such as spreadsheets. WebAssembly writes the bytes to the picked file or downloads them, and Desktop writes them to the chosen path. Use it instead of calling `PromptFileSaveAsync` and writing to the returned location, which on WebAssembly is only a file name

### Changed

- `FileSystemAccessFileSaveService`'s public constructor takes an `IJSRuntime` alongside `IFileSystemAccessService`. Apps that register it through `AddFileSaveService` or `AddWebAssemblyServices` need no change
- `IFileSaveService` has a new member, so custom implementations must add the byte array overload

### Notes

- `PromptFileSaveAsync` behaves as before: on WebAssembly it returns only the chosen file's name and still throws `UnsupportedBrowserApiException` where the API is missing

## [0.19.8] - 2026-09-22

### Fixed

- `ShellQuoting.QuoteWindows` (and so `QuotePlatform` and `QuoteIfNeeded` on Windows) escaped for cmd.exe, but `ShellExecutor` never runs arguments through cmd.exe on Windows; it hands them to CreateProcess, whose parser knows nothing about `%`, `^` or `!` and treats backslashes as literal unless they come before a quote. Every quoted value reached the child corrupted: `100%` arrived as `100%%`, `a^b` as `a^^b`, `hi!` as `hi^!` and `C:\Users\tom` as `C:\\Users\\tom`. It now follows the CreateProcess / `CommandLineToArgvW` rules: wrap in quotes, escape `"` as `\"`, double only the backslashes that come before a quote or the closing quote, and leave everything else alone. macOS and Linux were never affected

### Added

- `ShellCommand.ArgumentList` and `WithArgumentList(...)`, the argument-list form of `Arguments`. Each value reaches the child process exactly as given and callers never quote. On Windows and for direct execution the values go straight into `ProcessStartInfo.ArgumentList`; through the macOS and Linux shell the executor POSIX-quotes `Command` and every argument itself when building the `-c` string. Setting both `Arguments` and `ArgumentList` throws `ArgumentException`
- `WasmShellExecutor` passes `ArgumentList` to registered C# and JavaScript handlers as-is, and `WasmShellProcess` to C# handlers, instead of parsing a string
- `ContextPanelItem.ExactRouteMatch`. When true, route highlighting matches only the `RoutePrefix` route itself (ignoring the query string and fragment), not the routes nested beneath it, while double clicking still navigates to `RoutePrefix`. It is for an index page whose child pages have panel items of their own, such as a sessions list beside one item per session: with a plain prefix both icons light up on a child page, and the workaround of passing a null `RoutePrefix` off the index route also took away the double click's destination

### Security

- On Windows, a `.cmd` or `.bat` target runs through cmd.exe even when launched directly, and .NET's `ArgumentList` quoting does not protect against cmd.exe (the BatBadBut class, CVE-2024-24576). `ShellExecutor` throws `NotSupportedException` when an `ArgumentList` value for a batch file contains anything other than letters, digits, spaces and `_ - . , / : = @ + \ ~`. Launch the real `.exe` where one exists (the native Claude Code installer ships `claude.exe`)

### Notes

- `Mythetech.Framework`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` all move to `0.19.8`. Desktop skips `0.19.7` and WebAssembly skips `0.19.1` through `0.19.7` because those numbers already belong to other packages
- `QuoteWindows` output changes, but only from wrong to right: nothing correct depended on the old output
- `Command` is only quoted by the executor in `ArgumentList` mode. With the legacy `Arguments` string it is still inserted into the shell command as given, so existing callers that pre-quote it or pass a shell snippet keep working. Callers that pre-quote `Command` (Horizon's language server preparer) should move to `ArgumentList` and drop the quoting, since a pre-quoted `Command` is used verbatim as `FileName` on Windows and will not launch
- `Process.Start` with a bare name such as `claude` searches for `.exe` only, never `.cmd`, so npm-installed CLIs need a resolved path on Windows
- `QuoteWindows` is not safe for batch files either. Prefer `ArgumentList` everywhere; `ShellQuoting` remains for callers building strings

## [0.19.6] - 2026-09-18

### Changed

- `Mythetech.Framework.Desktop` moves to `Mythetech.Hermes` and `Mythetech.Hermes.Blazor` 1.4.0, which add native notifications via `HermesApplication.Notifications` and the `INativeNotifications` DI contract. Hermes 1.4.0 introduces no new packages and no native dependencies

### Notes

- Only `Mythetech.Framework.Desktop` is bumped. `0.19.3` through `0.19.5` are skipped because those numbers already belong to `Mythetech.Framework` only releases

## [0.19.5] - 2026-09-16

### Changed

- `InMemoryMessageBus.PublishAsync` no longer allocates per publish when consumers complete synchronously. Consumer, subscriber and pipe lists are cached as arrays, a cancellation source is only created when a timeout is set, activity names are cached per message type and only used when a listener is attached, and only consumers that actually suspend are awaited. A publish to 16 synchronous consumers went from 1,247 ns and 4,016 B to 222 ns and 0 B; with 16 consumers that yield, from 18.2 µs and 10,458 B to 16.7 µs and 4,085 B
- `SendAsync` also skips the cancellation source when no timeout is set and reuses cached activity names
- Consumer filters are now evaluated for each consumer just before it is invoked, rather than for all consumers up front

### Fixed

- A `Subscribe` racing the `Unsubscribe` of the last subscriber for a message type could add the consumer to a list that had just been removed, so it silently never received messages. Subscriber lists are now replaced under the lock instead of mutated

### Added

- `Mythetech.Framework.Benchmarks`, a BenchmarkDotNet project measuring `InMemoryMessageBus.PublishAsync` for consumers that complete synchronously and consumers that yield, at fan-outs of 1, 4 and 16, against a direct fan-out without the bus. It runs in-process because BenchmarkDotNet 0.15.8 has no .NET 11 moniker

### Notes

- Only `Mythetech.Framework` is bumped
- .NET 11 runtime async was evaluated alongside this and not adopted. After these changes it made publishing slightly slower and allocated more (112 B on every publish, about twice as much with yielding consumers), and Mono, which runs Blazor WebAssembly in .NET 11, cannot run it. Worth revisiting on .NET 11 GA or .NET 12

## [0.19.4] - 2026-09-14

### Changed

- Material Symbols Rounded is now embedded in `Mythetech.Framework` at `_content/Mythetech.Framework/fonts/material-symbols-rounded.woff2` and declared by `mythetech.css`. The framework owns the icon font version, every consuming app picks it up through the stylesheet it already links, and icons render without a network connection
- The `@import` of the Azure CDN `material-symbols.css` is gone. That file only pinned Google's CSS, whose `@font-face` still pointed at `fonts.gstatic.com`, so the CDN never removed the runtime dependency on Google

### Added

- `scripts/update-material-symbols.sh` fetches the latest Google Fonts release, downloads the woff2 over the embedded copy and updates the `material-symbols-version` tag in `mythetech.css`. Run it, review the diff, bump the package

### Notes

- Apps should remove their own `<link>` to the Google or CDN Material Symbols stylesheet once they upgrade. Leaving it in place is harmless but reintroduces the network fetch
- The embedded build is the default-axes font (weight 400, no FILL, GRAD or opsz ranges) matching what the CDN served. The `.material-symbols-filled` class defined in some apps sets `FILL` and was never honoured by that build either. Nothing applies the class, so it can be deleted rather than supported

## [0.19.3] - 2026-09-12

### Added

- Double clicking a `ContextPanelItem` in the `AppContextDrawer` navigates to its `RoutePrefix` and collapses the drawer. The icon rail was panel state only, so reaching a page meant clicking the icon, moving into the panel, and clicking again. Panels without a `RoutePrefix` (plugin panels) ignore the gesture
- `ContextPanelItem` renders a `data-panel-id` attribute, so hosts and tests can target a specific panel icon

### Notes

- The browser fires `click`, `click`, `dblclick`, so both single clicks toggle the panel before the double click is seen. `AppContextDrawer` forces the drawer closed on navigation rather than inheriting whatever those clicks left behind, which keeps the end state deterministic
- Double clicking the panel for the page you are already on is a no-op, leaving the two clicks to behave as a plain toggle. A nested page such as `/Endpoints/my-endpoint` still counts as somewhere to navigate away from, so double clicking there takes you up to `/Endpoints`
- Only `Mythetech.Framework` is bumped. `0.19.2` is skipped because that number already belongs to the `Mythetech.Framework.Desktop` only release below

## [0.19.2] - 2026-09-11

### Fixed

- `Mythetech.Framework.Desktop` upgraded to `Mythetech.Hermes.Blazor` 1.3.1, which aligns `Microsoft.AspNetCore.Components.WebView` with the .NET 11 shared framework. The 1.3.0 package embedded the 10.x `blazor.webview.js` against the RC1 `Components.Web` runtime, so any app rendering a `Virtualize` failed at first render with `Blazor._internal.Virtualize.setAnchorMode is not a function`
- Only `Mythetech.Framework.Desktop` is bumped; the other packages stay on their current versions

## [0.19.1] - 2026-09-11

### Removed

- Photino host support from `Mythetech.Framework.Desktop`. Hermes is the only desktop host; nothing in the suite has referenced Photino since Hermes 1.0. Gone: `DesktopHost.Photino`, `AddPhotinoServices()`, `IPhotinoAppProvider`, `PhotinoInteropFileOpenService`, `PhotinoInteropFileSaveService` and the `PhotinoBlazorApp.RegisterProvider()` extensions. `AddDesktopServices()` now defaults to `DesktopHost.Hermes`
- The `Photino.Blazor` package dependency, and with it `Photino.NET` and `Photino.Native`

### Changed

- `Mythetech.Framework.Desktop` now references `Microsoft.Extensions.Logging.Console` directly. Photino brought it transitively and every desktop host calls `AddConsole()`, so keeping it explicit means this stays a patch release. Hosts can take the reference themselves later
- The desktop sample host runs on Hermes
- `Mythetech.Framework` drops the `photino` package tag; bumped to 0.19.1 alongside Desktop

## [0.19.0] - 2026-09-09

### Added

- Guarded JS interop in `Mythetech.Framework.Infrastructure.Guards`, for the new .NET 11 `BL0016` analyzer
  - `InvokeVoidSafeAsync` and `InvokeSafeAsync<T>` ignore a torn-down runtime and rethrow genuine JavaScript errors. Prefer these
  - `TryInvokeVoidAsync` and `TryInvokeAsync<T>` return a `JsInvokeResult` / `JsInvokeResult<T>` carrying `JsInvokeStatus` (`Success`, `Disconnected`, `Failed`) for call sites that act on the difference
  - Disconnection means `JSDisconnectedException` or `ObjectDisposedException`; a `JSException` is a genuine fault and is never treated as disconnection. Anything else propagates
  - See `docs/Infrastructure/Guards/JsInterop.md`

### Fixed

- `DesktopPluginAssetLoader` marked plugin assets as loaded even when the injecting JS call never reached the browser, so an asset lost to a teardown race was never retried. The bookkeeping is now conditional on the call succeeding
- `JsGuardService` treats an unreachable runtime as "not ready" rather than throwing

### Changed

- Retargeted to `net11.0` on the .NET 11 RC1 SDK, pinned via the `sdk` section of `global.json`; CI resolves the SDK from that file instead of a hardcoded `dotnet-version`
- `Mythetech.Framework.AI.Generator` stays on `netstandard2.0`, as source generators must
- Upgraded to Hermes 1.3.0
- Microsoft package pins moved to their latest stable versions (`10.0.12`, Roslyn `5.9.0`, hot reload `10.0.204`). Only packages carrying SDK-locked runtime assets need the RC build, and none of the packable projects do, so all four packages ship with stable dependencies
- Removed the explicit `Microsoft.Extensions.DependencyInjection.Abstractions` reference. .NET 11 reports it as automatically available via `NU1510`, and referencing it explicitly now fails restore

## [0.18.2] - 2026-09-05

### Added

- Key binding subsystem for rebindable keyboard shortcuts
  - `AddKeyBindings()` declares actions, each with an optional default binding, so an action can ship unbound and be assigned by the user later
  - `AddKeyBindingSettings()` adds a shortcuts section to the settings panel and persists overrides
  - `<MtKeyBindings />` registers a `MudHotkey` per bound action; unbound actions register nothing
  - `MtKeyBindingsEditor`, `MtKeyBindingRecorder` and `MtKeyBindingDisplay` provide the settings UI
  - Handlers receive `IMessageBus` and are declared alongside the action
  - Located in the `Mythetech.Framework.Infrastructure.Keyboard` namespace
- Text variant of `CopyButton`

### Changed

- Upgraded Hermes, Desktop, and test packages; resolved vulnerable SQLite dependencies

## [0.18.1] - 2026-05-17

### Added

- `CopyButton` component: cross-platform copy to clipboard with an inline checkmark animation instead of a toast, plus success and error states
- Blazor Server sample host

### Changed

- Clipboard copy reworked to a JS approach that also works under Blazor Server
- WebAssembly services reorganized into a `Services/` folder

## [0.18.0] - 2026-05-10

### Changed

- Plugin storage takes an app name for its base directory so hosts no longer collide on a shared path
- Framework icons standardized on Material Symbols

## [0.17.5] - 2026-05-07

### Fixed

- Settings panel contrast issues

## [0.17.0 - 0.17.4] - 2026-05-02

### Breaking Changes

Command palette providers now receive the query string, so a provider can decide whether to respond to it (for example only answering when the input starts with `>`). Migration is to implement the new signature; the parameter can be ignored.

### Added

- Command palette hosts can opt out of the default hotkey registration

### Fixed

- Command grouping, result ordering, command parsing, and keyboard scroll behavior in the palette
- Command scoring tuned for better matches

## [0.16.2] - 2026-05-01

### Fixed

- Plugin manifests fetched without cache control headers so updates are picked up
- Deleted plugins clean up their files properly

## [0.16.1] - 2026-04-28

### Added

- Shared `NavLink` component
- Fonts and icon assets now ship with the framework instead of being duplicated per app

## [0.16.0] - 2026-04-28

### Changed

- Upgraded Hermes packages for the Hermes GA release

## [0.15.1 - 0.15.2] - 2026-04-24

### Added

- `MtNumericField` component
- Settings sections can be hidden more easily, and sections whose settings are all hidden no longer render

## [0.15.0] - 2026-04-23

### Breaking Changes

Desktop storage classes have been reorganized into provider-specific namespaces under `Storage/`.

| Old Namespace                                             | New Namespace                                |
| --------------------------------------------------------- | -------------------------------------------- |
| `Mythetech.Framework.Desktop` (LiteDbPluginStorage, etc.) | `Mythetech.Framework.Desktop.Storage.LiteDb` |
| `Mythetech.Framework.Desktop.Settings`                    | `Mythetech.Framework.Desktop.Storage.LiteDb` |
| `Mythetech.Framework.Desktop.Queue`                       | `Mythetech.Framework.Desktop.Storage.LiteDb` |

**Migration:** Update `using` directives in consuming projects. Registration extension method names are unchanged; add `using Mythetech.Framework.Desktop.Storage.LiteDb;` where `AddPluginStorage`, `AddDesktopSettingsStorage`, `AddPluginStateProvider`, or `AddLiteDbQueue` are called.

### Added

- SQLite storage provider for Desktop as an alternative to LiteDB, using `Microsoft.Data.Sqlite`
  - `SqlitePluginStorage` / `SqlitePluginStorageFactory` - implements `IPluginStorage` / `IPluginStorageFactory`
  - `SqliteSettingsStorage` - implements `ISettingsStorage`
  - `SqlitePluginStateProvider` - implements `IPluginStateProvider`
  - `SqliteQueue<T>` / `SqliteQueueFactory` - implements `IQueue<T>` / `IQueueFactory`
  - Registration via `AddSqlitePluginStorage()`, `AddSqliteSettingsStorage()`, `AddSqlitePluginStateProvider()`, `AddSqliteQueue()`
  - Located in `Mythetech.Framework.Desktop.Storage.Sqlite` namespace

### Changed

- `Mythetech.Framework` version bumped from 0.14.1 to 0.15.0
- `Mythetech.Framework.Desktop` version bumped from 0.14.0 to 0.15.0
- `Mythetech.Framework.WebAssembly` version bumped from 0.14.0 to 0.15.0

## [0.14.0] - 2026-04-22

### Breaking Changes

Primitive framework components now use the `Mt` prefix to avoid confusion with HTML elements and MudBlazor components. Composed/feature components with descriptive names are unchanged.

| Old Name     | New Name       |
| ------------ | -------------- |
| `Button`     | `MtButton`     |
| `IconButton` | `MtIconButton` |
| `Switch<T>`  | `MtSwitch<T>`  |
| `Badge`      | `MtBadge`      |
| `Kbd`        | `MtKbd`        |

**Migration:** Find and replace component tag names in your `.razor` files. Namespaces (`Mythetech.Framework.Components.Buttons`, `.Switch`, `.Badge`, `.Kbd`) are unchanged, so `@using` directives do not need updating.

### Added

- `MtTextField<T>` - Dense text input component with floating label, adornments, clearable, error state, and multiline support
- `MtSelect<T>` / `MtSelectItem<T>` - Dense select dropdown with keyboard navigation, floating label, and adornment support
- `ProtectedTextField` now renders `MtTextField` when `Dense="true"`, providing the compact styling

### Changed

- `Mythetech.Framework` version bumped from 0.13.6 to 0.14.0
- `Mythetech.Framework.Desktop` version bumped from 0.13.4 to 0.14.0
- `Mythetech.Framework.WebAssembly` version bumped from 0.13.4 to 0.14.0

## [0.13.6] - 2026-04-20

### Added

- Separate active state classes for page and panel navigation
- Route prefix matching so multi-route pages keep their context menu item highlighted
- CSS utility for merging and deduplicating class lists

## [0.13.0 - 0.13.5] - 2026-04-09 to 2026-04-18

### Changed

- Upgraded MudBlazor to v9

### Added

- Command Palette and `Kbd` components
- `IconButton` component with built in tooltip support

### Fixed

- `JsGuard` polling race condition when waiting on script load, and error content shown for JS timeouts
- CSS that bypassed the MudBlazor theme system
- Removed a registration extension that could block startup

## [0.12.7 - 0.12.8] - 2026-04-07 to 2026-04-08

### Added

- Privacy settings and dialog
- Option to hide individual settings from the settings UI

## [0.12.1 - 0.12.2] - 2026-04-04

### Added

- `JsGuard` components for gating UI on JS availability

### Security

- Fixed a zip slip vulnerability in plugin directory extraction

## [0.12.0] - 2026-04-03

### Breaking Changes

The observability abstractions were dropped. They wrapped standard APIs without adding value; use the underlying logging and telemetry APIs directly.

### Added

- `ToolCommand` / `ToolQuery` attributes and the `Mythetech.Framework.AI.Generator` source generator, which builds AI tool definitions from XML documentation comments and those attributes
- The previous attribute remains supported for manually authored tools

## [0.11.0 - 0.11.1] - 2026-02-02

### Added

- Observability packages
- Queue abstraction backed by LiteDB

## [0.10.0] - 2026-01-31

### Added

- Cross-platform shell command execution for Desktop and WebAssembly
- `IAsyncInitializationHook` for use with `IAsyncInitializationHost`, deferring async settings initialization until after the UI renders
- Improved Hermes support and result handling

## [0.9.0 - 0.9.1] - 2026-01-28

### Added

- Hermes desktop provider (experimental)
- NuGet auth for GitHub Packages

## [0.8.0 - 0.8.1] - 2026-01-20 to 2026-01-23

### Added

- Feature flag system
- Plugin auto install, and settings registration methods that work with DI
- Improved update settings UI

## [0.7.0 - 0.7.1] - 2026-01-17

### Added

- App context panel / drawer
- Additional `ComponentConsumer` overloads

### Fixed

- Updates no longer block startup, and update errors are handled properly
- Asset loading conflicts with Monaco

## [0.6.0 - 0.6.1] - 2026-01-14 to 2026-01-15

### Added

- Plugin lifecycle events, plugin settings, and a retry button on the plugin error boundary
- Button component reworked with a code behind and a fuller parameter set

### Changed

- HTTP MCP transport improvements
- Secret manager dialog and settings nav polish

## [0.5.0 - 0.5.7] - 2026-01-12 to 2026-01-13

### Added

- Settings framework ported to framework level: async API over the message bus, typed domain configuration models, and dynamic UI generation for dialogs
- Dynamic settings content sections and support for additional settings ids
- `VirtualizeContainer` and `VirtualizeGrid` for large data sets with volatile height or width (splitter resizing and similar)

### Changed

- Framework plugin and MCP configuration moved onto the new settings framework

### Fixed

- Settings control styling and the boolean settings editor
- Plugin asset encoding

## [0.4.0] - 2026-01-11

### Added

- Toggleable MCP tools
- Documentation for the infrastructure APIs

## [0.3.0 - 0.3.3] - 2026-01-08

### Added

- MCP framework with HTTP transport

## [0.2.0 - 0.2.9] - 2025-12-31 to 2026-01-07

### Added

- Secrets framework with a native secret manager implementation
- Plugin management dialog and registry service, plugin folder open, and dev / preview plugin support
- Message bus query support
- `IRuntimeEnvironment` abstraction and basic environment support
- Clipboard, dialog, and snackbar command providers for Desktop, plus a notification bar component
- Basic telemetry support
- `HoverStack` component
- Service to reveal files and folders in the OS file explorer
- Platform guards for framework code

## [0.1.0 - 0.1.14] - 2025-12-28 to 2025-12-30

### Breaking Changes

Packages were renamed to the `Mythetech.Framework` naming scheme.

### Added

- Generic plugin framework: persistence model, asset loading and preloading, component metadata, URL uploads, plugin level icons, and a plugin guard component
- Test workflow for pull requests

## [0.0.1 - 0.0.9] - 2025-04-27 to 2025-12-24

### Added

- Initial shared component library and storybook, extracting common non-trivial components from the apps
- Tabs with icon, color, and selection-by-name support
- `ProgressCountdown`, `ExternalLink`, `Badge`, and light / dark toggle components
- `ILinkOpenService` with WebAssembly and Desktop (Photino) implementations
- File services
- Message bus documentation and storybook examples

### Changed

- Upgraded to .NET 10
- NuGet package publishing workflow

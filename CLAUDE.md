# Mythetech.Framework

> Shared C# patterns, Blazor UI conventions, state management, and testing patterns are in the **global CLAUDE.md** (`~/.claude/CLAUDE.md`). This file covers framework-specific development workflow.

## Project Structure

- **Mythetech.Framework** - Infrastructure with no UI dependency (message bus, settings, secrets, shell, MCP, feature flags)
- **Mythetech.Framework.Components** - Blazor component library, plus the infrastructure that needs Blazor or MudBlazor (plugins, key bindings, JS guards)
- **Mythetech.Framework.WebAssembly** — WebAssembly-specific implementations
- **Mythetech.Framework.Desktop** — Desktop specific implementations
- **Mythetech.Framework.Storybook** — Component showcase and testing
- **Mythetech.Framework.Test** — Unit tests
- **samples/** — Sample applications demonstrating framework usage

## Adding New Components

1. **Create the component** in `Mythetech.Framework.Components/Components/[ComponentName]/`
2. **Add a storybook** in `Mythetech.Framework.Storybook/Stories/[ComponentName].stories.razor`
   - Include multiple stories showing different states and configurations
   - See existing stories (e.g., `Button.stories.razor`, `Badge.stories.razor`) for patterns
3. **Add unit tests** if the component has logic that should be tested

## Framework or Components

- `Mythetech.Framework` never references Blazor, MudBlazor or JS interop. New infrastructure goes there unless it needs one of them.
- `Mythetech.Framework.Components` depends on `Mythetech.Framework`, never the other way round.
- Types in Components use the `Mythetech.Framework.*` namespaces, and its CSS and JS are served from `_content/Mythetech.Framework/`.
- Consumers and `SettingsBase` types that an assembly scan should find go in `Mythetech.Framework`, not Components. Apps pass `typeof(IConsumer<>).Assembly` or `typeof(SettingsBase).Assembly` to mean all of the Framework's.

## Target Frameworks

- `Mythetech.Framework`, `Mythetech.Framework.Components`, `Mythetech.Framework.Desktop` and `Mythetech.Framework.WebAssembly` target `net10.0;net11.0`. `net10.0` is the floor: don't use an API that only exists in a newer .NET without a per-framework fallback.
- Microsoft package references are conditioned per target framework, and each must come from that framework's .NET major (`10.0.x` for `net10.0`, `11.0.x` for `net11.0`). Never share one version across target frameworks.
- Desktop's process groups (`ShellCommand.OwnProcessGroup`) use .NET 11 process APIs, so on `net10.0` they throw `PlatformNotSupportedException`. Keep that code behind `#if NET11_0_OR_GREATER`.
- Desktop can only target the frameworks its Hermes version ships. Samples, the Storybook and benchmarks stay on `net11.0`.
- The tests run on every target framework. A test that needs a newer .NET skips itself on older ones, as the process group tests do with `ProcessGroupSupport.SkipOnNet10()`.
- The `net11.0` build compiles against .NET 11's Components, which ship the `BL0012` and `BL0016` analyzers. Fix their findings with `Infrastructure.Guards` (see `docs/Infrastructure/Guards/JsInterop.md`) rather than suppressing them.

## Build Commands

```bash
# Build entire solution
dotnet build

# Run tests
dotnet test

# Run storybook
dotnet run --project Mythetech.Framework.Storybook
```

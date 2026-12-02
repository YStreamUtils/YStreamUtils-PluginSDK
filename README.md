# YStreamUtils.SDK

The official .NET 11 SDK for building plugins and registry distributions for **YStreamUtils**.

## Quick Start

### 1. Implement a Plugin

Implement `IPlugin` directly or inherit from `PluginBase<TSettings>` for automatic JSON settings deserialization and `IAsyncDisposable` support:

```csharp
using YStreamUtils.SDK.Plugin;

public sealed class MyPluginSettings
{
    public string Endpoint { get; set; } = "https://example.com";
}

public sealed class MyPlugin : PluginBase<MyPluginSettings>
{
    public override Task InitializeAsync()
    {
        // Perform startup initialization
        return Task.CompletedTask;
    }

    protected override Task OnSettingsUpdatedAsync(MyPluginSettings settings)
    {
        // React to updated settings (also accessible via Settings)
        return Task.CompletedTask;
    }

    protected override ValueTask OnDisposeAsync()
    {
        // Clean up resources on unload
        return ValueTask.CompletedTask;
    }
}
```

### 2. Declare the Assembly Manifest

Decorate your plugin assembly with `[assembly: PluginManifest(...)]` so tooling and registries can extract your `PluginManifest` via `ToManifest()`.

> **Note:** `Tags` (e.g., `["network"]`, `["obs"]`) are purely descriptive labels indicating what a plugin does—they have no security or sandboxing implications.

```csharp
using YStreamUtils.SDK.Plugin;

[assembly: PluginManifest(
    "MyPlugin",
    "v1.0.0",
    "Example YStreamUtils plugin",
    "MyOrg",
    "MyRepo",
    ["network"],
    ["author-handle"],
    typeof(MyPluginSettings))]
```

#### Custom Documentation URLs (Monorepos)

By default, registries resolve `README.md` and `CHANGELOG.md` from the root of the source repository. For monorepo plugins or custom documentation locations, set `ReadmeUrl` and `ChangelogUrl` as named properties on `PluginManifestAttribute`:

```csharp
[assembly: PluginManifest(
    "OBS_Plugin",
    "v1.0.16",
    "The official YStreamUtils OBS Integrations",
    "YStreamUtils",
    "YStreamUtils-Plugin-Registry",
    ["network"],
    ["ysnt-yes"],
    typeof(OBS_Plugin.OBS_Plugin_Settings))
{
    ReadmeUrl = "https://raw.githubusercontent.com/YStreamUtils/YStreamUtils-Plugin-Registry/master/plugins/OBS_Plugin/README.md",
    ChangelogUrl = "https://raw.githubusercontent.com/YStreamUtils/YStreamUtils-Plugin-Registry/master/plugins/OBS_Plugin/CHANGELOG.md"
}]
```

## API Overview

### `YStreamUtils.SDK.Plugin`

| Type | Description |
| :--- | :--- |
| `IPlugin` | Core plugin lifecycle interface (`InitializeAsync`, `SettingsUpdatedAsync`). |
| `PluginBase<TSettings>` | Base class providing case-insensitive JSON settings deserialization into `Settings`, `OnSettingsUpdatedAsync`, and `OnDisposeAsync`. |
| `PluginManifestAttribute` | Assembly-level attribute for plugin metadata, with `ToManifest()` conversion and optional `ReadmeUrl` / `ChangelogUrl` overrides. |
| `PluginManifest` | JSON-serializable manifest record (`Name`, `Version`, `Tags`, `Authors`, `Source`, `Documentation`). |
| `SourceConfig` | Source repository metadata (`Owner`, `Repository`). |
| `DocumentationConfig` | Documentation metadata (`Description`, optional `ReadmeUrl`, optional `ChangelogUrl`). |
| `ICacheProvider` / `ICacheProvider<T>` | Key-value caching capability (`GetAsync`, `SetAsync`, `RemoveAsync`). |
| `Permission` | Standard host permission enum (`FileRead`, `FileWrite`, `Network`, `YouTube`, `Twitch`). |

### `YStreamUtils.SDK.Registry`

| Type | Description |
| :--- | :--- |
| `RegistryDistribution` | Registry index model containing `Name`, `Description`, `Source`, and `Plugins` (`List<PluginManifest>`). |

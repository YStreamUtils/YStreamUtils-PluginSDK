using System.Text.Json;

namespace YStreamUtils.SDK.Plugin;

/// <summary>
/// Defines the core lifecycle contract implemented by all YStreamUtils plugins.
/// </summary>
public interface IPlugin
{
    /// <summary>
    /// Called by the host when the plugin is loaded and initialized.
    /// </summary>
    /// <returns>A task representing the asynchronous initialization operation.</returns>
    Task InitializeAsync() => Task.CompletedTask;

    /// <summary>
    /// Called by the host when the plugin's JSON settings payload is updated.
    /// </summary>
    /// <param name="newSettings">The serialized JSON settings string.</param>
    /// <returns>A task representing the asynchronous update operation.</returns>
    Task SettingsUpdatedAsync(string newSettings) => Task.CompletedTask;
}

/// <summary>
/// Base class for plugins with strongly typed settings, handling JSON deserialization
/// and <see cref="IAsyncDisposable"/> cleanup automatically.
/// </summary>
/// <typeparam name="TSettings">The settings class type deserialized from the host's JSON payload.</typeparam>
public abstract class PluginBase<TSettings> : IPlugin, IAsyncDisposable
    where TSettings : class, new()
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Gets the current deserialized plugin settings instance.
    /// </summary>
    protected TSettings Settings { get; private set; } = new();

    /// <inheritdoc />
    public virtual Task InitializeAsync() => Task.CompletedTask;

    async Task IPlugin.SettingsUpdatedAsync(string newSettings)
    {
        Settings = string.IsNullOrWhiteSpace(newSettings)
            ? new TSettings()
            : JsonSerializer.Deserialize<TSettings>(newSettings, SerializerOptions) ?? new TSettings();

        await OnSettingsUpdatedAsync(Settings);
    }

    /// <summary>
    /// Invoked after <see cref="Settings"/> has been updated from a new JSON payload.
    /// </summary>
    /// <param name="settings">The newly deserialized settings instance.</param>
    /// <returns>A task representing the asynchronous handler.</returns>
    protected abstract Task OnSettingsUpdatedAsync(TSettings settings);

    /// <inheritdoc />
    public ValueTask DisposeAsync() => OnDisposeAsync();

    /// <summary>
    /// Override to release unmanaged or asynchronous resources when the plugin is unloaded.
    /// </summary>
    /// <returns>A <see cref="ValueTask"/> representing the asynchronous dispose operation.</returns>
    protected virtual ValueTask OnDisposeAsync() => ValueTask.CompletedTask;
}
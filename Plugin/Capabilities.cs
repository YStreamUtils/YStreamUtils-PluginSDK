namespace YStreamUtils.SDK.Plugin;

/// <summary>
/// Provides key-value caching capabilities to plugins.
/// </summary>
public interface ICacheProvider
{
    /// <summary>
    /// Retrieves a cached value by key.
    /// </summary>
    /// <typeparam name="TValue">The expected type of the cached value.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="ct">A cancellation token.</param>
    /// <returns>The cached value, or <c>default</c> if not found.</returns>
    Task<TValue?> GetAsync<TValue>(string key, CancellationToken ct = default);

    /// <summary>
    /// Stores a value in the cache under the specified key.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to cache.</typeparam>
    /// <param name="key">The cache key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="expiry">Optional expiration duration.</param>
    /// <param name="ct">A cancellation token.</param>
    /// <returns>A task representing the asynchronous cache write.</returns>
    Task SetAsync<TValue>(string key, TValue value, TimeSpan? expiry = null, CancellationToken ct = default);

    /// <summary>
    /// Removes a cached entry by key.
    /// </summary>
    /// <param name="key">The cache key to remove.</param>
    /// <param name="ct">A cancellation token.</param>
    /// <returns>A task representing the asynchronous removal.</returns>
    Task RemoveAsync(string key, CancellationToken ct = default);
}

/// <summary>
/// Scoped <see cref="ICacheProvider"/> marker interface associated with a specific plugin or component type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The scoping type (typically the plugin class).</typeparam>
public interface ICacheProvider<out T> : ICacheProvider { }
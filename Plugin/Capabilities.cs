namespace YStreamUtils.SDK.Plugin;

public interface ICacheProvider
{
    Task<TValue?> GetAsync<TValue>(string key, CancellationToken ct = default);
    Task SetAsync<TValue>(string key, TValue value, TimeSpan? expiry = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
}

public interface ICacheProvider<out T> : ICacheProvider { }
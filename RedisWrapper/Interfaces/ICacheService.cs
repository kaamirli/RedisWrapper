namespace RedisWrapper.Interfaces;
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null);
    Task RemoveAsync(string key);
    Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> acquireData, TimeSpan? expirationTime = null);
}

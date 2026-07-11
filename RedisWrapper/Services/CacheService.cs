using RedisWrapper.Connection;
using RedisWrapper.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisWrapper.Services;
public class CacheService : ICacheService
{
    private readonly IDatabase _database;

    public CacheService(RedisConnectionProvider connectionProvider)
    {
        _database = connectionProvider.GetDatabase();
    }
    public async Task<T?> GetAsync<T>(string key)
    {
        var value = await _database.StringGetAsync(key);
        if (value.IsNullOrEmpty)
        {
            return default(T);
        }
        var data= JsonSerializer.Deserialize<T>(value);
        return data;
    }

    public async Task<T?> GetOrSetAsync<T>(string key, Func<Task<T>> acquireData, TimeSpan? expirationTime = null)
    {
        var cachedData= await GetAsync<T>(key);
        if (cachedData is not null)
        {
            return cachedData;
        }
        var freshData = await acquireData();
        if (freshData != null)
        {
            await SetAsync(key, freshData, expirationTime);
        }
        return freshData;
    }

    public Task RemoveAsync(string key)
    {
        return _database.KeyDeleteAsync(key);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null)
    {
        string json = JsonSerializer.Serialize(value);

        if (expirationTime is null)
        {
            await _database.StringSetAsync(key, json);
        }
        else
        {
            await _database.StringSetAsync(key, json, expirationTime.Value);
        }
    }
}

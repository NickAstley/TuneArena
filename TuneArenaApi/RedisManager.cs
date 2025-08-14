using StackExchange.Redis;
using System.Text.Json;

namespace TuneArenaApi;

public class RedisManager
{
    private readonly IDatabase _db;

    public RedisManager(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var serializedValue = JsonSerializer.Serialize(value);
        await _db.StringSetAsync(key, serializedValue, expiry);
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var serializedValue = await _db.StringGetAsync(key);
        return serializedValue != RedisValue.Null
            ? JsonSerializer.Deserialize<T>(serializedValue)
            : default;
    }

    public async Task DeleteAsync(string key)
    {
        await _db.KeyDeleteAsync(key);
    }
}

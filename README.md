Configuration 🛠️
Register the Redis wrapper in your Program.cs or Startup.cs using the provided extension method. You will need to provide your Redis connection string.

C#
using RedisWrapper;

var builder = WebApplication.CreateBuilder(args);

// Add the Redis wrapper to your Dependency Injection container
builder.Services.AddMyGenericRedis(builder.Configuration.GetConnectionString("Redis"));
Usage 💡
Inject the ICacheService into your classes (Controllers, Services, etc.) to interact with Redis.

1. Basic Set and Get
C#
public class UserService
{
    private readonly ICacheService _cacheService;

    public UserService(ICacheService cacheService)
    {
        _cacheService = cacheService;
    }

    public async Task SaveUserAsync(User user)
    {
        // Save to Redis with a 10-minute expiration
        await _cacheService.SetAsync($"user:{user.Id}", user, TimeSpan.FromMinutes(10));
    }

    public async Task<User?> GetUserAsync(int id)
    {
        // Retrieve and automatically deserialize from Redis
        return await _cacheService.GetAsync<User>($"user:{id}");
    }
}
2. The Cache-Aside Pattern (GetOrSet)
The most powerful feature is GetOrSetAsync. If the data is not in the cache, it will execute the provided function (e.g., a database call), save the result to Redis, and return the data.

C#
public async Task<UserProfile> GetProfileAsync(int userId)
{
    return await _cacheService.GetOrSetAsync(
        key: $"profile:{userId}",
        acquireData: () => _database.GetProfileFromSqlAsync(userId), // Only runs if cache misses
        expirationTime: TimeSpan.FromHours(1)
    );
}
Requirements 📋
.NET 6.0 or higher

StackExchange.Redis

License 📄
This project is licensed under the MIT License.
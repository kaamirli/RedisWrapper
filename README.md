# RedisWrapper 📦

A lightweight, high-performance generic Redis cache wrapper for .NET applications, built on top of `StackExchange.Redis`.

---

## Features ✨

* **Generic Interface:** Automatically handles JSON serialization and deserialization of your C# objects.
* **Thread-Safe Connection Management:** Uses a Singleton `ConnectionMultiplexer` to ensure optimal resource usage.
* **Cache-Aside Pattern Built-In:** Includes a `GetOrSetAsync` method to automatically fetch and cache database queries in one line of code.
* **Dependency Injection Ready:** Simple, one-line setup for `IServiceCollection`.

---

## Installation 🚀

Install the package via the .NET CLI:

```bash
dotnet add package Custom.RedisWrapper
```
---

## Configuration 🛠️

Register the Redis wrapper in your `Program.cs` or `Startup.cs` using the provided extension method. You will need to provide your Redis connection string.

```csharp
using RedisWrapper;

var builder = WebApplication.CreateBuilder(args);

// Add the Redis wrapper to your Dependency Injection container
builder.Services.AddMyGenericRedis(builder.Configuration.GetConnectionString("Redis"));
```

---

## Usage 💡

Inject the `ICacheService` into your classes (Controllers, Services, etc.) to interact with Redis.

### 1. Basic Set and Get

```csharp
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
```

### 2. The Cache-Aside Pattern (GetOrSet)

The most powerful feature is `GetOrSetAsync`. If the data is not in the cache, it will execute the provided function (e.g., a database call), save the result to Redis, and return the data.

```csharp
public async Task<UserProfile> GetProfileAsync(int userId)
{
    return await _cacheService.GetOrSetAsync(
        key: $"profile:{userId}",
        acquireData: () => _database.GetProfileFromSqlAsync(userId), // Only runs if cache misses
        expirationTime: TimeSpan.FromHours(1)
    );
}
```

---

## Requirements 📋

* .NET 6.0 or higher
* StackExchange.Redis

---

## License 📄

This project is licensed under the MIT License.

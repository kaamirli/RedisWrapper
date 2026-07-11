using Microsoft.Extensions.DependencyInjection;
using RedisWrapper.Connection;
using RedisWrapper.Interfaces;
using RedisWrapper.Services;

namespace RedisWrapper;
public static class RedisServiceCollectionExtensions
{
    public static IServiceCollection AddMyGenericRedis(
            this IServiceCollection services,
            string connectionString)
    {
       services.AddSingleton(implementationInstance: new RedisConnectionProvider(connectionString));
       services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}

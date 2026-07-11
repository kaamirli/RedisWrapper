using StackExchange.Redis;

namespace RedisWrapper.Connection;
public class RedisConnectionProvider
{
    private readonly Lazy<ConnectionMultiplexer> _lazyConnection;
    public RedisConnectionProvider(string connectionString)
    {
     _lazyConnection = new Lazy<ConnectionMultiplexer>(() => 
     ConnectionMultiplexer.Connect(connectionString));
    }

    public ConnectionMultiplexer Connection => _lazyConnection.Value;
    public IDatabase GetDatabase()=>Connection.GetDatabase();
}

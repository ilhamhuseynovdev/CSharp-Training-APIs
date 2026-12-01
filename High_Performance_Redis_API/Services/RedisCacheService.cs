using High_Performance_Redis_API.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text.Json;

namespace High_Performance_Redis_API.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly IConnectionMultiplexer _connectionMultiplexer;

        public RedisCacheService(IDistributedCache distributedCache, IConnectionMultiplexer connectionMultiplexer)
        {
            _distributedCache = distributedCache;
            _connectionMultiplexer = connectionMultiplexer;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var cacheData = await _distributedCache.GetStringAsync(key);

            if (cacheData is null)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(cacheData);
        }

        public async Task RemoveAsync(string key)
        {
            await _distributedCache.RemoveAsync(key);
        }

        public async Task RemoveByPrefixAsync(string prefix)
        {
            var endpoints = _connectionMultiplexer.GetEndPoints();
            var server = _connectionMultiplexer.GetServer(endpoints.First());
            var database = _connectionMultiplexer.GetDatabase();

            var keys = server.Keys(pattern: $"*{prefix}*").ToArray();
            if (keys.Length > 0)
            {
                database.KeyDelete(keys);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan expiration)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            var serilazedData = JsonSerializer.Serialize(value);


            await _distributedCache.SetStringAsync(key, serilazedData, options);
        }
    }
}

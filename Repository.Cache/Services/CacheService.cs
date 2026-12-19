using Microsoft.Extensions.Caching.Memory;
using Repository.Abstractions;
using System;
using System.Threading.Tasks;

namespace Repository.Cache
{
    public class CacheService : IRepository 
    {
        // The asynchronous interface allows the in-memory cache to be replaced with other storage implementation without changing its consumers.
        private readonly IMemoryCache _cache; 

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<T> Get<T>(string key)
        {
            return Task.FromResult(_cache.TryGetValue<T>(key, out T value) ? value : default);
        }

        public Task Remove(string key)
        {
            _cache.Remove(key);

            return Task.CompletedTask;
        }

        public Task Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            if(expiration.HasValue)
            {
                _cache.Set(key, value, expiration.Value);
            }
            else
            {
                _cache.Set(key, value);
            }

            return Task.CompletedTask;
        }
    }
}

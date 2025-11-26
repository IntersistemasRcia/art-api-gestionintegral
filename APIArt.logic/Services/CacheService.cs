using APIArt.core.Contracts;
using Microsoft.Extensions.Caching.Memory;
namespace APIArt.logic.Services;

public class CacheService : ICacheService
{
    private readonly MemoryCache _cache;

    public CacheService()
    {
        _cache = new MemoryCache(new MemoryCacheOptions());
    }

    public void Set<T>(string key, T value, int? expSeconds = null)
    {
        if (expSeconds != null)
        {
            _cache.Set(key, value, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(expSeconds.Value)
            });
            //_cache.Set(key, value, DateTimeOffset.UtcNow.AddMinutes(10));
        }
        else
        {
            _cache.Set(key, value);
        }
    }

    public T Get<T>(string key)
    {
        return _cache.Get<T>(key);
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
    }
}

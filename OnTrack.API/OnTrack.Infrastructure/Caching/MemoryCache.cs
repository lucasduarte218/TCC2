using Microsoft.Extensions.Caching.Memory;
using OnTrack.Application.Interfaces.Caching;
using System.Text.Json;

namespace OnTrack.Infrastructure.Caching;

public class MemoryCache(IMemoryCache memoryCache) : IItemCache
{
    private readonly MemoryCacheEntryOptions options = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12),
        SlidingExpiration = TimeSpan.FromHours(1)
    };

    public T? Get<T>(object key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (key.GetType().IsValueType)
        {
            return memoryCache.Get<T>(key);
        }
        else
        {
            string newKey = JsonSerializer.Serialize(key);
            return memoryCache.Get<T>(newKey);
        }
    }

    public void Set<T>(object key, T value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (key.GetType().IsValueType)
        {
            memoryCache.Set(key, value, options);
        }
        else
        {
            string newKey = JsonSerializer.Serialize(key);
            memoryCache.Set(newKey, value, options);
        }
    }
}
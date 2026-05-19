using Microsoft.Extensions.Caching.Memory;

public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? expiration = null)
    {
        if (_cache.TryGetValue(key, out T value))
        {
            Console.WriteLine("CACHE HIT");
            return value;
        }

        Console.WriteLine("DB CALL");

        value = await factory();

        _cache.Set(
            key,
            value,
            expiration ?? TimeSpan.FromMinutes(5)
        );

        return value;
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
    }
}
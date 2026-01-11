using Inovola.Weather.Domain.Entities;
using Inovola.Weather.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;



public class WeatherService : IWeatherService
{
    private readonly IWeatherRepository _repo;
    private readonly IMemoryCache _cache;

    public WeatherService(IWeatherRepository repo, IMemoryCache cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public Weather GetWeather(string city)
    {
        var cacheKey = $"Weather_{city.ToLowerInvariant()}";

        // Try to get the weather from cache
        if (_cache.TryGetValue(cacheKey, out var cachedWeatherObj) && cachedWeatherObj is Weather cachedWeather)
        {
            return cachedWeather;
        }

        // If not in cache, get from repository
        var weather = _repo.Get(city);

        // Only cache if result is not null
        if (weather != null)
        {
            // Set cache options: absolute expiration 10 minutes, sliding expiration 2 minutes
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(10))
                .SetSlidingExpiration(TimeSpan.FromMinutes(2));

            _cache.Set(cacheKey, weather, cacheEntryOptions);
        }

        return weather;
    }
}

using Inovola.Weather.Domain.Entities;

public interface IWeatherService
{
    Weather GetWeather(string city);
}

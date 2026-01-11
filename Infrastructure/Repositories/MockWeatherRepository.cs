using Inovola.Weather.Domain.Entities;
using Inovola.Weather.Domain.Interfaces;

public class MockWeatherRepository : IWeatherRepository
{
    public Weather Get(string city) =>
    new Weather { City = city, Temperature = 25, Summary = "Sunny" };
}

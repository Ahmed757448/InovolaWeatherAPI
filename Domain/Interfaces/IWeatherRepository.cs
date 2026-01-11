using Inovola.Weather.Domain.Entities;

namespace Inovola.Weather.Domain.Interfaces
{
    public interface IWeatherRepository
    {
        Inovola.Weather.Domain.Entities.Weather Get(string city);
    }
}

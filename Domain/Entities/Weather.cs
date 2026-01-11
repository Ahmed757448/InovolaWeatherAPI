
namespace Inovola.Weather.Domain.Entities;
public class Weather
{
    public string City { get; set; } = string.Empty;
    public int Temperature { get; set; }
    public string Summary { get; set; } = string.Empty;
}

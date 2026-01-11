
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inovola_WeatherAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/weather")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _service;
        public WeatherController(IWeatherService service) => _service = service;

        [HttpGet]
        public IActionResult Get(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return BadRequest("City is required");

            return  Ok(_service.GetWeather(city));

        }
    }
}


using Inovola.Weather.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
namespace Inovola_WeatherAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public IActionResult Register(User u)
            => Ok(new { token = _auth.Register(u.Username, u.Password) });

        [HttpPost("login")]
        public IActionResult Login(User u)
        {
            var token = _auth.Login(u.Username, u.Password);
            return token == null ? Unauthorized() : Ok(new { token });
        }
    }
}
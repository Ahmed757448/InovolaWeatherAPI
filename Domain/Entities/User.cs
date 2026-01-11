
using System.ComponentModel.DataAnnotations;

namespace Inovola.Weather.Domain.Entities;
public class User
{
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}

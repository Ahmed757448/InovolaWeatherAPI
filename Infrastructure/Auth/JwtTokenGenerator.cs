
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public class JwtTokenGenerator : ITokenGenerator
{
    public string Generate(string username)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("INOVOLA_SECRET_KEY_12345678901234567890"));

        var token = new JwtSecurityToken(
            claims: new[] { new Claim(ClaimTypes.Name, username) },
            expires: DateTime.Now.AddHours(1),
            signingCredentials:
                new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

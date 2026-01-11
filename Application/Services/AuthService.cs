
using Inovola.Weather.Domain.Entities;
using Inovola.Weather.Domain.Interfaces;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly ITokenGenerator _token;

    public AuthService(IUserRepository repo, ITokenGenerator token)
    {
        _repo = repo;
        _token = token;
    }

    public string Register(string username, string password)
    {
        _repo.Add(new User { Username = username, Password = password });
        return _token.Generate(username);
    }

    public string? Login(string username, string password)
    {
        var user = _repo.Get(username, password);
        return user == null ? null : _token.Generate(username);
    }
}

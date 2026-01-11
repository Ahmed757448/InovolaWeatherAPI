
using Inovola.Weather.Domain.Entities;
using Inovola.Weather.Domain.Interfaces;

public class InMemoryUserRepository : IUserRepository
{
    private static readonly List<User> _users = new();

    public void Add(User user) => _users.Add(user);

    public User? Get(string username, string password)
        => _users.FirstOrDefault(u =>
            u.Username == username && u.Password == password);
}


using Inovola.Weather.Domain.Entities;
namespace Inovola.Weather.Domain.Interfaces;
public interface IUserRepository
{
    void Add(User user);
    User? Get(string username, string password);
}

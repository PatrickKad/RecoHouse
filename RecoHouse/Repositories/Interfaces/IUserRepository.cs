using RecoHouse.Dtos;
using RecoHouse.Entities;

namespace RecoHouse.Repositories.Interfaces;
public interface IUserRepository
{
    UserDto GetUser(User user);
}

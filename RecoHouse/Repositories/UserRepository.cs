using RecoHouse.Dtos;
using RecoHouse.Entities;
using RecoHouse.Repositories.Interfaces;

namespace RecoHouse.Repositories;
public class UserRepository : IUserRepository
{
    private readonly List<UserDto> users = new();

    public UserRepository()
    {
        users.Add(new UserDto
        {
            Username = "Admin",
            Password = "admin1",
            Role = "Admin"
        });
        users.Add(new UserDto
        {
            Username = "Ram",
            Password = "ram1",
            Role = "User"
        });
        users.Add(new UserDto
        {
            Username = "Gita",
            Password = "gita1",
            Role = "User"
        });
    }
    public UserDto GetUser(User user)
    {
        return users.Where(x => x.Username.ToLower() == user.Username.ToLower() && x.Password == user.Password).FirstOrDefault();
    }
}

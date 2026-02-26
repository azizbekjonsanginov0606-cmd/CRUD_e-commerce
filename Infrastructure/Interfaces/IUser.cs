using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IUser
{
    void AddUser(User user);
    List<User> GetAllUsers();
    User GetUserById(int id);
    void UpdateUser(User user);
    void DeleteUser(int id);
}

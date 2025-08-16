using ITRootsTask.Models;

namespace ITRootsTask.Repositories;

public interface IUserRepository
{
    User? GetUserByUsernameAndPassword(string username, string password);
    void AddUser(User user);
    bool UsernameExists(string username);
    void VerifyUserByEmail(string email);
    User? GetUserByUsername(string username);
    User? GetUserByEmail(string email);
    void MarkUserAsVerified(string email);
}

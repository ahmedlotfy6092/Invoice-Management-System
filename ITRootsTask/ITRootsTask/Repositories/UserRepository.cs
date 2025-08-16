using ITRootsTask.Models;
using ITRootsTask.Repositories;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly ITRootsDBContext _context;
    
    public UserRepository(ITRootsDBContext context)
    {
        _context = context;
    }

    public User? GetUserByUsernameAndPassword(string username, string password)
    {
        // You should hash and compare passwords in production!
        return _context.Users
            .FirstOrDefault(u => u.UserName == username && u.Password == password);
    }

    public void AddUser(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public bool UsernameExists(string username)
    {
        return _context.Users.Any(u => u.UserName == username);
    }

    public void VerifyUserByEmail(string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            user.IsVerified = true;
            _context.SaveChanges();
        }
    }

    public User? GetUserByUsername(string username )
    {
        return _context.Users
            .FirstOrDefault(u => u.UserName == username );
    }

    public User? GetUserByEmail(string email)
    {
        return _context.Users.FirstOrDefault(u => u.Email == email);
    }

    public void MarkUserAsVerified(string email)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            user.IsVerified = true;
            _context.SaveChanges();
        }
    }
}
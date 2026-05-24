using SmartCampus.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SmartCampus.Infrastructure.Data;

namespace SmartCampus.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly SmartCampusDbContext _context;

    public UserRepository(SmartCampusDbContext context)
    {
        _context = context;
    }

    public User GetByEmailAndPassword(string email, string password)
    {
        return _context.Users
            .First(u => u.Email == email && u.Password == password);
    }

    public User GetById(int id)
    {
        return _context.Users.First(u => u.Id == id);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public List<User> GetAll()
    {
        return _context.Users.ToList();
    }
}

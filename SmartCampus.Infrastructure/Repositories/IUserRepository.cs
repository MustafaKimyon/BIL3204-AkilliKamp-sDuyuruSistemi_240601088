using SmartCampus.Domain.Entities;

namespace SmartCampus.Infrastructure.Repositories;

public interface IUserRepository
{
    User GetByEmailAndPassword(string email, string password);
    User GetById(int id);
    void Add(User user);
    List<User> GetAll();
}

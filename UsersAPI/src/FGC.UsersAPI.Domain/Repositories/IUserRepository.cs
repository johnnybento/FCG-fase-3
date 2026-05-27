using FGC.UsersAPI.Domain.Entities;

namespace FGC.UsersAPI.Domain.Repositories;

public interface IUserRepository : IRepository<User, Guid>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}

using FGC.UsersAPI.Domain.Entities;
using FGC.UsersAPI.Domain.Repositories;
using FGC.UsersAPI.Domain.ValueObjects;
using FGC.UsersAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FGC.UsersAPI.Infrastructure.Repositories;

public class UserRepository : EfRepository<User, Guid>, IUserRepository
{
    public UserRepository(UsersDbContext db)
        : base(db)
    {
    }

    public override async Task<User?> GetByIdAsync(Guid id)
    {
        return await Set.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var emailValue = Email.Create(normalized);
        return await Set.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == emailValue);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        var emailValue = Email.Create(normalized);
        return await Set.AsNoTracking()
            .AnyAsync(u => u.Email == emailValue);
    }
}

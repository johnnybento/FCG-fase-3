using FGC.UsersAPI.Domain.Common;
using FGC.UsersAPI.Domain.Repositories;
using FGC.UsersAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FGC.UsersAPI.Infrastructure.Repositories;

public abstract class EfRepository<TEntity, TId> : IRepository<TEntity, TId>
    where TEntity : EntityBase<TId>
{
    protected readonly UsersDbContext Db;
    protected readonly DbSet<TEntity> Set;

    protected EfRepository(UsersDbContext db)
    {
        Db = db;
        Set = db.Set<TEntity>();
    }

    public abstract Task<TEntity?> GetByIdAsync(TId id);

    public async Task AddAsync(TEntity entity)
    {
        await Set.AddAsync(entity);
        await Db.SaveChangesAsync();
    }
}

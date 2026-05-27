using FGC.UsersAPI.Domain.Common;

namespace FGC.UsersAPI.Domain.Repositories;

public interface IRepository<TEntity, TId> where TEntity : IEntity<TId>
{
    Task<TEntity?> GetByIdAsync(TId id);
    Task AddAsync(TEntity entity);
}

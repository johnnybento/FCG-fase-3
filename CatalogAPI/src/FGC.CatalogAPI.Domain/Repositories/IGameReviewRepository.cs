using FGC.CatalogAPI.Domain.Entities;

namespace FGC.CatalogAPI.Domain.Repositories;

public interface IGameReviewRepository
{
    Task AddAsync(GameReview review, CancellationToken cancellationToken);
    Task<IReadOnlyList<GameReview>> GetByGameIdAsync(Guid gameId, CancellationToken cancellationToken);
}

using FGC.CatalogAPI.Application.Games.DTOs;

namespace FGC.CatalogAPI.Application.Abstractions;

public interface IGameCacheService
{
    Task<IReadOnlyList<GameDto>?> GetAllGamesAsync(CancellationToken cancellationToken);
    Task SetAllGamesAsync(IReadOnlyList<GameDto> games, CancellationToken cancellationToken);
    Task InvalidateAllGamesAsync(CancellationToken cancellationToken);
}

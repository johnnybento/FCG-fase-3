using FGC.CatalogAPI.Application.Abstractions;
using FGC.CatalogAPI.Application.Games.DTOs;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Queries.GetAllGames;

public class GetAllGamesQueryHandler : IRequestHandler<GetAllGamesQuery, IReadOnlyList<GameDto>>
{
    private readonly IGameRepository _games;
    private readonly IGameCacheService _cache;

    public GetAllGamesQueryHandler(IGameRepository games, IGameCacheService cache)
    {
        _games = games;
        _cache = cache;
    }

    public async Task<IReadOnlyList<GameDto>> Handle(GetAllGamesQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cache.GetAllGamesAsync(cancellationToken);
        if (cached is not null)
            return cached;

        var list = await _games.GetAllAsync(cancellationToken);
        var result = list.Select(g => new GameDto(g.Id, g.Title, g.Description, g.Price)).ToList();

        await _cache.SetAllGamesAsync(result, cancellationToken);
        return result;
    }
}

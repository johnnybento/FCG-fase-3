using FGC.CatalogAPI.Application.Abstractions;
using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Exceptions;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Games.Commands.CreateGame;

public class CreateGameCommandHandler : IRequestHandler<CreateGameCommand, GameCreatedDto>
{
    private readonly IGameRepository _games;
    private readonly IGameCacheService _cache;

    public CreateGameCommandHandler(IGameRepository games, IGameCacheService cache)
    {
        _games = games;
        _cache = cache;
    }

    public async Task<GameCreatedDto> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        if (await _games.TitleExistsAsync(title, null, cancellationToken))
            throw new DomainException("A game with this title already exists.");

        var game = Game.Create(title, request.Description, request.Price);
        await _games.AddAsync(game);
        await _cache.InvalidateAllGamesAsync(cancellationToken);

        return new GameCreatedDto(game.Id, game.Title, game.Description, game.Price);
    }
}

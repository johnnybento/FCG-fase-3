using System.Text.Json;
using FGC.CatalogAPI.Application.Abstractions;
using FGC.CatalogAPI.Application.Games.DTOs;
using Microsoft.Extensions.Caching.Distributed;

namespace FGC.CatalogAPI.Infrastructure.Caching;

public class GameCacheService : IGameCacheService
{
    private readonly IDistributedCache _cache;
    private const string GamesAllKey = "catalog:games:all";
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public GameCacheService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<IReadOnlyList<GameDto>?> GetAllGamesAsync(CancellationToken cancellationToken)
    {
        var cached = await _cache.GetStringAsync(GamesAllKey, cancellationToken);
        if (cached is null) return null;
        return JsonSerializer.Deserialize<List<GameDto>>(cached);
    }

    public async Task SetAllGamesAsync(IReadOnlyList<GameDto> games, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(games);
        await _cache.SetStringAsync(GamesAllKey, json, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        }, cancellationToken);
    }

    public async Task InvalidateAllGamesAsync(CancellationToken cancellationToken)
    {
        await _cache.RemoveAsync(GamesAllKey, cancellationToken);
    }
}

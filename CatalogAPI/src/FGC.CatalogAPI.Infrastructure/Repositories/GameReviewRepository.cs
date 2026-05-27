using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FGC.CatalogAPI.Infrastructure.Repositories;

public class GameReviewRepository : IGameReviewRepository
{
    private readonly IMongoCollection<GameReview> _collection;

    public GameReviewRepository(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? "mongodb://fcgadmin:Mongo%40FCG2025%21@localhost:27017";

        var client = new MongoClient(connectionString);
        var database = client.GetDatabase("fcg_catalog");
        _collection = database.GetCollection<GameReview>("game_reviews");
    }

    public async Task AddAsync(GameReview review, CancellationToken cancellationToken)
    {
        review.Id = ObjectId.GenerateNewId().ToString();
        await _collection.InsertOneAsync(review, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<GameReview>> GetByGameIdAsync(Guid gameId, CancellationToken cancellationToken)
    {
        return await _collection
            .Find(r => r.GameId == gameId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}

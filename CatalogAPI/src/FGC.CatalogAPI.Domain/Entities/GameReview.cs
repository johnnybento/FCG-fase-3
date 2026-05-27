namespace FGC.CatalogAPI.Domain.Entities;

public class GameReview
{
    public string Id { get; set; } = null!;
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static GameReview Create(Guid gameId, Guid userId, int rating, string comment)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");

        return new GameReview
        {
            GameId = gameId,
            UserId = userId,
            Rating = rating,
            Comment = comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}

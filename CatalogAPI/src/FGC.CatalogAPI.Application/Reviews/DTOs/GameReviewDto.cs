namespace FGC.CatalogAPI.Application.Reviews.DTOs;

public record GameReviewDto(string Id, Guid GameId, Guid UserId, int Rating, string Comment, DateTime CreatedAt);

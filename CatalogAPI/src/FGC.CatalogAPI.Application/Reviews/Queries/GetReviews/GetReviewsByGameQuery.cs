using FGC.CatalogAPI.Application.Reviews.DTOs;
using MediatR;

namespace FGC.CatalogAPI.Application.Reviews.Queries.GetReviews;

public record GetReviewsByGameQuery(Guid GameId) : IRequest<IReadOnlyList<GameReviewDto>>;

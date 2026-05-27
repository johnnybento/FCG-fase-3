using FGC.CatalogAPI.Application.Reviews.DTOs;
using MediatR;

namespace FGC.CatalogAPI.Application.Reviews.Commands.CreateReview;

public record CreateReviewCommand(Guid GameId, Guid UserId, int Rating, string Comment)
    : IRequest<GameReviewDto>;

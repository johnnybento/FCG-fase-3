using FGC.CatalogAPI.Application.Reviews.DTOs;
using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Reviews.Commands.CreateReview;

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, GameReviewDto>
{
    private readonly IGameReviewRepository _reviews;

    public CreateReviewCommandHandler(IGameReviewRepository reviews)
    {
        _reviews = reviews;
    }

    public async Task<GameReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var review = GameReview.Create(request.GameId, request.UserId, request.Rating, request.Comment);
        await _reviews.AddAsync(review, cancellationToken);
        return new GameReviewDto(review.Id, review.GameId, review.UserId, review.Rating, review.Comment, review.CreatedAt);
    }
}

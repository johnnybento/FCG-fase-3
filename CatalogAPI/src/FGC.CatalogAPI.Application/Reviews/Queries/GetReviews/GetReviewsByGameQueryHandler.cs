using FGC.CatalogAPI.Application.Reviews.DTOs;
using FGC.CatalogAPI.Domain.Repositories;
using MediatR;

namespace FGC.CatalogAPI.Application.Reviews.Queries.GetReviews;

public class GetReviewsByGameQueryHandler : IRequestHandler<GetReviewsByGameQuery, IReadOnlyList<GameReviewDto>>
{
    private readonly IGameReviewRepository _reviews;

    public GetReviewsByGameQueryHandler(IGameReviewRepository reviews)
    {
        _reviews = reviews;
    }

    public async Task<IReadOnlyList<GameReviewDto>> Handle(GetReviewsByGameQuery request, CancellationToken cancellationToken)
    {
        var reviews = await _reviews.GetByGameIdAsync(request.GameId, cancellationToken);
        return reviews
            .Select(r => new GameReviewDto(r.Id, r.GameId, r.UserId, r.Rating, r.Comment, r.CreatedAt))
            .ToList();
    }
}

using FGC.CatalogAPI.Application.Reviews.Commands.CreateReview;
using FGC.CatalogAPI.Application.Reviews.DTOs;
using FGC.CatalogAPI.Application.Reviews.Queries.GetReviews;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FGC.CatalogAPI.API.Controllers;

[ApiController]
[Route("api/games/{gameId:guid}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly ISender _mediator;

    public ReviewsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<GameReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GameReviewDto>>> GetByGame(
        Guid gameId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetReviewsByGameQuery(gameId), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(GameReviewDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<GameReviewDto>> Create(
        Guid gameId,
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CreateReviewCommand(gameId, request.UserId, request.Rating, request.Comment),
            cancellationToken);

        return CreatedAtAction(nameof(GetByGame), new { gameId }, result);
    }
}

public record CreateReviewRequest(Guid UserId, int Rating, string Comment);

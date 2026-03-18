using System.Security.Claims;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Reviews and ratings endpoints.
/// </summary>
public class ReviewsController : ApiController
{
    private readonly IReviewService _reviewService;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(IReviewService reviewService, ILogger<ReviewsController> logger)
    {
        _reviewService = reviewService;
        _logger = logger;
    }

    /// <summary>
    /// Create a review for a completed job. Client only.
    /// </summary>
    [HttpPost("{jobId:guid}")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateReview(
        Guid jobId,
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _reviewService.CreateReviewAsync(userId.Value, jobId, request, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get the review for a specific job.
    /// </summary>
    [HttpGet("job/{jobId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReviewByJobId(
        Guid jobId,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetReviewByJobIdAsync(jobId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get all visible reviews for a tradie. Public endpoint.
    /// </summary>
    [HttpGet("tradie/{tradieProfileId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ReviewSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReviewsByTradieId(
        Guid tradieProfileId,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetReviewsByTradieIdAsync(tradieProfileId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get rating summary for a tradie. Public endpoint.
    /// </summary>
    [HttpGet("tradie/{tradieProfileId:guid}/summary")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TradieRatingSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTradieRatingSummary(
        Guid tradieProfileId,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetTradieRatingSummaryAsync(tradieProfileId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Tradie responds to a review. Tradie only.
    /// </summary>
    [HttpPut("{reviewId:guid}/respond")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RespondToReview(
        Guid reviewId,
        [FromBody] TradieRespondRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _reviewService.RespondToReviewAsync(userId.Value, reviewId, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

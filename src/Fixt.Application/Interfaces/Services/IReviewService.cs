using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing reviews and ratings.
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// Create a review for a completed job. Only the job owner (client) can leave a review.
    /// </summary>
    Task<Result<ReviewDto>> CreateReviewAsync(
        Guid userId,
        Guid jobId,
        CreateReviewRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the review for a specific job.
    /// </summary>
    Task<Result<ReviewDto>> GetReviewByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all visible reviews for a tradie.
    /// </summary>
    Task<Result<IReadOnlyList<ReviewSummaryDto>>> GetReviewsByTradieIdAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get rating summary for a tradie (average, count, breakdowns).
    /// </summary>
    Task<Result<TradieRatingSummaryDto>> GetTradieRatingSummaryAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Allow the reviewed tradie to respond to a review.
    /// </summary>
    Task<Result<ReviewDto>> RespondToReviewAsync(
        Guid userId,
        Guid reviewId,
        TradieRespondRequest request,
        CancellationToken cancellationToken = default);
}

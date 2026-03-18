namespace Fixt.Application.DTOs;

/// <summary>
/// Full review details.
/// </summary>
public record ReviewDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid ClientProfileId,
    string ClientName,
    Guid TradieProfileId,
    string TradieBusinessName,
    int Rating,
    int? QualityRating,
    int? CommunicationRating,
    int? TimelinessRating,
    int? ValueRating,
    string? Comment,
    bool? WouldRecommend,
    string? TradieResponse,
    DateTime? TradieRespondedAt,
    bool IsVisible,
    DateTime CreatedAt);

/// <summary>
/// Compact review for lists.
/// </summary>
public record ReviewSummaryDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    string ClientName,
    int Rating,
    string? Comment,
    bool? WouldRecommend,
    bool HasTradieResponse,
    DateTime CreatedAt);

/// <summary>
/// Request to create a review for a completed job.
/// </summary>
public record CreateReviewRequest(
    int Rating,
    int? QualityRating,
    int? CommunicationRating,
    int? TimelinessRating,
    int? ValueRating,
    string? Comment,
    bool? WouldRecommend);

/// <summary>
/// Request for a tradie to respond to a review.
/// </summary>
public record TradieRespondRequest(
    string Response);

/// <summary>
/// Rating summary for a tradie profile.
/// </summary>
public record TradieRatingSummaryDto(
    Guid TradieProfileId,
    string BusinessName,
    decimal AverageRating,
    int TotalReviews,
    decimal? AverageQualityRating,
    decimal? AverageCommunicationRating,
    decimal? AverageTimelinessRating,
    decimal? AverageValueRating,
    int RecommendCount,
    int[] RatingDistribution);

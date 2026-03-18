using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Persistence.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IClientProfileRepository _clientProfileRepository;
    private readonly ITradieProfileRepository _tradieProfileRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly FixtDbContext _dbContext;

    public ReviewService(
        IReviewRepository reviewRepository,
        IJobRepository jobRepository,
        IClientProfileRepository clientProfileRepository,
        ITradieProfileRepository tradieProfileRepository,
        IDateTimeService dateTimeService,
        FixtDbContext dbContext)
    {
        _reviewRepository = reviewRepository;
        _jobRepository = jobRepository;
        _clientProfileRepository = clientProfileRepository;
        _tradieProfileRepository = tradieProfileRepository;
        _dateTimeService = dateTimeService;
        _dbContext = dbContext;
    }

    public async Task<Result<ReviewDto>> CreateReviewAsync(
        Guid userId,
        Guid jobId,
        CreateReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        // Verify caller is a client
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<ReviewDto>("Client profile not found. Please create a profile first.");

        // Get job with full details
        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<ReviewDto>("Job not found.");

        // Only the job owner can leave a review
        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<ReviewDto>("You can only review your own jobs.");

        // Only completed jobs can be reviewed
        if (job.Status != JobStatus.Completed)
            return Result.Failure<ReviewDto>("Only completed jobs can be reviewed.");

        // Check if a review already exists for this job
        var existingReview = await _reviewRepository.GetByJobIdAsync(jobId, cancellationToken);
        if (existingReview != null)
            return Result.Failure<ReviewDto>("A review has already been submitted for this job.");

        // Get the tradie profile from the accepted quote
        if (job.AcceptedQuoteId == null)
            return Result.Failure<ReviewDto>("No accepted quote found for this job.");

        var acceptedQuote = job.Quotes?.FirstOrDefault(q => q.Id == job.AcceptedQuoteId);
        if (acceptedQuote == null)
            return Result.Failure<ReviewDto>("Accepted quote not found.");

        var tradieProfile = await _tradieProfileRepository.GetByIdAsync(acceptedQuote.TradieProfileId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<ReviewDto>("Tradie profile not found.");

        // Create the review
        var review = new Review
        {
            JobId = jobId,
            ClientProfileId = clientProfile.Id,
            TradieProfileId = tradieProfile.Id,
            Rating = request.Rating,
            QualityRating = request.QualityRating,
            CommunicationRating = request.CommunicationRating,
            TimelinessRating = request.TimelinessRating,
            ValueRating = request.ValueRating,
            Comment = request.Comment,
            WouldRecommend = request.WouldRecommend,
            IsVisible = true
        };

        await _reviewRepository.AddAsync(review, cancellationToken);

        // Update tradie profile stats
        await UpdateTradieRatingStatsAsync(tradieProfile.Id, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(review, job.Title, clientProfile.User.FullName, tradieProfile.BusinessName));
    }

    public async Task<Result<ReviewDto>> GetReviewByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetByJobIdAsync(jobId, cancellationToken);
        if (review == null)
            return Result.Failure<ReviewDto>("No review found for this job.");

        return Result.Success(MapToDto(
            review,
            review.Job.Title,
            review.ClientProfile.User?.FullName ?? "Unknown",
            review.TradieProfile.BusinessName));
    }

    public async Task<Result<IReadOnlyList<ReviewSummaryDto>>> GetReviewsByTradieIdAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _tradieProfileRepository.GetByIdAsync(tradieProfileId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<IReadOnlyList<ReviewSummaryDto>>("Tradie profile not found.");

        var reviews = await _reviewRepository.GetByTradieIdAsync(tradieProfileId, cancellationToken);

        var dtos = reviews.Select(MapToSummaryDto).ToList();
        return Result.Success<IReadOnlyList<ReviewSummaryDto>>(dtos);
    }

    public async Task<Result<TradieRatingSummaryDto>> GetTradieRatingSummaryAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _tradieProfileRepository.GetByIdAsync(tradieProfileId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<TradieRatingSummaryDto>("Tradie profile not found.");

        var reviews = await _reviewRepository.GetByTradieIdAsync(tradieProfileId, cancellationToken);

        if (reviews.Count == 0)
        {
            return Result.Success(new TradieRatingSummaryDto(
                tradieProfileId,
                tradieProfile.BusinessName,
                0m,
                0,
                null,
                null,
                null,
                null,
                0,
                new int[5]));
        }

        var averageRating = Math.Round((decimal)reviews.Average(r => r.Rating), 2);

        var qualityRatings = reviews.Where(r => r.QualityRating.HasValue).ToList();
        var communicationRatings = reviews.Where(r => r.CommunicationRating.HasValue).ToList();
        var timelinessRatings = reviews.Where(r => r.TimelinessRating.HasValue).ToList();
        var valueRatings = reviews.Where(r => r.ValueRating.HasValue).ToList();

        var avgQuality = qualityRatings.Count > 0
            ? Math.Round((decimal)qualityRatings.Average(r => r.QualityRating!.Value), 2)
            : (decimal?)null;
        var avgCommunication = communicationRatings.Count > 0
            ? Math.Round((decimal)communicationRatings.Average(r => r.CommunicationRating!.Value), 2)
            : (decimal?)null;
        var avgTimeliness = timelinessRatings.Count > 0
            ? Math.Round((decimal)timelinessRatings.Average(r => r.TimelinessRating!.Value), 2)
            : (decimal?)null;
        var avgValue = valueRatings.Count > 0
            ? Math.Round((decimal)valueRatings.Average(r => r.ValueRating!.Value), 2)
            : (decimal?)null;

        var recommendCount = reviews.Count(r => r.WouldRecommend == true);

        // Rating distribution: index 0 = 1 star, index 4 = 5 stars
        var distribution = new int[5];
        foreach (var review in reviews)
        {
            if (review.Rating >= 1 && review.Rating <= 5)
                distribution[review.Rating - 1]++;
        }

        return Result.Success(new TradieRatingSummaryDto(
            tradieProfileId,
            tradieProfile.BusinessName,
            averageRating,
            reviews.Count,
            avgQuality,
            avgCommunication,
            avgTimeliness,
            avgValue,
            recommendCount,
            distribution));
    }

    public async Task<Result<ReviewDto>> RespondToReviewAsync(
        Guid userId,
        Guid reviewId,
        TradieRespondRequest request,
        CancellationToken cancellationToken = default)
    {
        // Verify caller is a tradie
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<ReviewDto>("Tradie profile not found.");

        // Get the review
        var review = await _reviewRepository.GetByIdAsync(reviewId, cancellationToken);
        if (review == null)
            return Result.Failure<ReviewDto>("Review not found.");

        // Only the reviewed tradie can respond
        if (review.TradieProfileId != tradieProfile.Id)
            return Result.Failure<ReviewDto>("You can only respond to reviews about your own work.");

        // Cannot respond more than once
        if (!string.IsNullOrEmpty(review.TradieResponse))
            return Result.Failure<ReviewDto>("You have already responded to this review.");

        review.TradieResponse = request.Response;
        review.TradieRespondedAt = _dateTimeService.UtcNow;

        _reviewRepository.Update(review);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Reload with full details for the DTO
        var fullReview = await _reviewRepository.GetByJobIdAsync(review.JobId, cancellationToken);
        if (fullReview == null)
            return Result.Failure<ReviewDto>("Failed to reload review.");

        return Result.Success(MapToDto(
            fullReview,
            fullReview.Job.Title,
            fullReview.ClientProfile.User?.FullName ?? "Unknown",
            tradieProfile.BusinessName));
    }

    #region Private Helpers

    private async Task UpdateTradieRatingStatsAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken)
    {
        var (average, count) = await _reviewRepository.GetTradieRatingAsync(tradieProfileId, cancellationToken);

        var tradieProfile = await _tradieProfileRepository.GetByIdAsync(tradieProfileId, cancellationToken);
        if (tradieProfile != null)
        {
            tradieProfile.AverageRating = average;
            tradieProfile.TotalReviews = count;
            _tradieProfileRepository.Update(tradieProfile);
        }
    }

    private static ReviewDto MapToDto(
        Review review,
        string jobTitle,
        string clientName,
        string tradieBusinessName) => new(
        review.Id,
        review.JobId,
        jobTitle,
        review.ClientProfileId,
        clientName,
        review.TradieProfileId,
        tradieBusinessName,
        review.Rating,
        review.QualityRating,
        review.CommunicationRating,
        review.TimelinessRating,
        review.ValueRating,
        review.Comment,
        review.WouldRecommend,
        review.TradieResponse,
        review.TradieRespondedAt,
        review.IsVisible,
        review.CreatedAt);

    private static ReviewSummaryDto MapToSummaryDto(Review review) => new(
        review.Id,
        review.JobId,
        review.Job?.Title ?? "Unknown",
        review.ClientProfile?.User?.FullName ?? "Unknown",
        review.Rating,
        review.Comment,
        review.WouldRecommend,
        !string.IsNullOrEmpty(review.TradieResponse),
        review.CreatedAt);

    #endregion
}

using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

public record JobDto(
    Guid Id,
    Guid ClientProfileId,
    string ClientName,
    string Title,
    string Description,
    string Category,
    string Address,
    string City,
    string Province,
    string? PostalCode,
    double? Latitude,
    double? Longitude,
    string? GooglePlaceId,
    decimal? BudgetMin,
    decimal? BudgetMax,
    DateTime? PreferredStartDate,
    string? Urgency,
    JobStatus Status,
    DateTime? PublishedAt,
    DateTime CreatedAt,
    int QuoteCount,
    Guid? AcceptedQuoteId);

public record JobSummaryDto(
    Guid Id,
    string Title,
    string Category,
    string City,
    string Province,
    decimal? BudgetMin,
    decimal? BudgetMax,
    JobStatus Status,
    DateTime? PublishedAt,
    int QuoteCount);

public record CreateJobRequest(
    string Title,
    string Description,
    string Category,
    string Address,
    string City,
    string Province,
    string? PostalCode,
    double? Latitude,
    double? Longitude,
    string? GooglePlaceId,
    decimal? BudgetMin,
    decimal? BudgetMax,
    DateTime? PreferredStartDate,
    string? Urgency);

public record UpdateJobRequest(
    string Title,
    string Description,
    string Category,
    string Address,
    string City,
    string Province,
    string? PostalCode,
    double? Latitude,
    double? Longitude,
    string? GooglePlaceId,
    decimal? BudgetMin,
    decimal? BudgetMax,
    DateTime? PreferredStartDate,
    string? Urgency);

using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

public record TradieProfileDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string BusinessName,
    string? RegistrationNumber,
    string PrimaryTrade,
    string? AdditionalTrades,
    int YearsExperience,
    string? Description,
    string? ServiceAreas,
    VerificationStatus VerificationStatus,
    VerificationStatus KycStatus,
    decimal AverageRating,
    int TotalReviews,
    int CompletedJobs,
    DateTime CreatedAt);

public record TradieProfileSummaryDto(
    Guid Id,
    string BusinessName,
    string PrimaryTrade,
    decimal AverageRating,
    int TotalReviews,
    int CompletedJobs,
    bool IsVerified);

public record CreateTradieProfileRequest(
    string BusinessName,
    string? RegistrationNumber,
    string PrimaryTrade,
    string? AdditionalTrades,
    int YearsExperience,
    string? Description,
    string? ServiceAreas);

public record UpdateTradieProfileRequest(
    string BusinessName,
    string? RegistrationNumber,
    string PrimaryTrade,
    string? AdditionalTrades,
    int YearsExperience,
    string? Description,
    string? ServiceAreas);

using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

public record QuoteDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid TradieProfileId,
    string TradieBusinessName,
    decimal AverageRating,
    int TotalReviews,
    decimal Amount,
    string Description,
    string? EstimatedDuration,
    DateTime? ProposedStartDate,
    DateTime? ValidUntil,
    string? TermsAndConditions,
    QuoteStatus Status,
    DateTime CreatedAt,
    IEnumerable<MilestoneDto>? ProposedMilestones);

public record QuoteSummaryDto(
    Guid Id,
    Guid TradieProfileId,
    string TradieBusinessName,
    decimal AverageRating,
    decimal Amount,
    string? EstimatedDuration,
    QuoteStatus Status,
    DateTime CreatedAt);

public record CreateQuoteRequest(
    Guid JobId,
    decimal Amount,
    string Description,
    string? EstimatedDuration,
    DateTime? ProposedStartDate,
    DateTime? ValidUntil,
    string? TermsAndConditions,
    IEnumerable<CreateMilestoneRequest>? ProposedMilestones);

public record MilestoneDto(
    Guid Id,
    int Order,
    string Title,
    string Description,
    decimal Amount,
    MilestoneStatus Status,
    DateTime? DueDate);

public record CreateMilestoneRequest(
    int Order,
    string Title,
    string Description,
    decimal Amount,
    DateTime? DueDate);

using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

/// <summary>
/// Escrow account details.
/// </summary>
public record EscrowDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    decimal TotalAmount,
    decimal FundedAmount,
    decimal HeldAmount,
    decimal ReleasedAmount,
    decimal RefundedAmount,
    bool IsFullyFunded,
    bool IsClosed,
    DateTime? FullyFundedAt,
    DateTime? ClosedAt,
    DateTime CreatedAt);

/// <summary>
/// Summary of escrow for job listings.
/// </summary>
public record EscrowSummaryDto(
    Guid Id,
    decimal TotalAmount,
    decimal FundedAmount,
    decimal HeldAmount,
    bool IsFullyFunded);

/// <summary>
/// Request to initiate escrow funding.
/// </summary>
public record FundEscrowRequest(
    /// <summary>
    /// Unique key for idempotency. Use format: "fund-{jobId}-{timestamp}" or UUID.
    /// </summary>
    string IdempotencyKey);

/// <summary>
/// Response after initiating escrow funding.
/// </summary>
public record FundEscrowResponse(
    Guid EscrowId,
    string ExternalReference,
    string? RedirectUrl,
    string Status);

/// <summary>
/// Request to release escrow funds to tradie wallet.
/// </summary>
public record ReleaseEscrowRequest(
    /// <summary>
    /// Unique key for idempotency. Use format: "release-{jobId}-{timestamp}" or UUID.
    /// </summary>
    string IdempotencyKey,
    
    /// <summary>
    /// Amount to release. If null, releases full held amount.
    /// </summary>
    decimal? Amount = null);

/// <summary>
/// Response after releasing escrow funds.
/// </summary>
public record ReleaseEscrowResponse(
    Guid EscrowId,
    Guid TransactionId,
    decimal AmountReleased,
    decimal RemainingHeld);

/// <summary>
/// Request to refund escrow to client.
/// </summary>
public record RefundEscrowRequest(
    string IdempotencyKey,
    decimal? Amount = null,
    string? Reason = null);

/// <summary>
/// Escrow transaction history entry.
/// </summary>
public record EscrowTransactionDto(
    Guid Id,
    string ReferenceNumber,
    TransactionType Type,
    decimal Amount,
    string Description,
    decimal? BalanceAfter,
    DateTime CreatedAt);

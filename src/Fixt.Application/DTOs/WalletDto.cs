using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

/// <summary>
/// Wallet details for a tradie.
/// </summary>
public record WalletDto(
    Guid Id,
    Guid TradieProfileId,
    decimal AvailableBalance,
    decimal PendingBalance,
    decimal TotalEarnings,
    decimal TotalWithdrawals,
    decimal TotalSubcontractorPayouts,
    bool IsFrozen,
    string? FreezeReason,
    DateTime CreatedAt);

/// <summary>
/// Summary of wallet for quick display.
/// </summary>
public record WalletSummaryDto(
    Guid Id,
    decimal AvailableBalance,
    decimal PendingBalance,
    bool IsFrozen);

/// <summary>
/// Transaction in wallet history.
/// </summary>
public record WalletTransactionDto(
    Guid Id,
    string ReferenceNumber,
    TransactionType Type,
    decimal Amount,
    string Description,
    decimal? BalanceAfter,
    string? ExternalReference,
    DateTime CreatedAt);

/// <summary>
/// Request to withdraw funds from wallet.
/// </summary>
public record WithdrawalRequest(
    /// <summary>
    /// Unique key for idempotency. Use format: "withdraw-{walletId}-{timestamp}" or UUID.
    /// </summary>
    string IdempotencyKey,
    
    /// <summary>
    /// Amount to withdraw in ZAR.
    /// </summary>
    decimal Amount,
    
    /// <summary>
    /// Withdrawal method (BankEFT, InstantEFT, EWallet).
    /// </summary>
    WithdrawalMethod Method,
    
    // Bank details (required for BankEFT/InstantEFT)
    string? BankName = null,
    string? BankAccountNumber = null,
    string? BankBranchCode = null,
    string? BankAccountHolderName = null,
    
    // eWallet details (required for EWallet)
    string? EWalletNumber = null);

/// <summary>
/// Payout/withdrawal details.
/// </summary>
public record PayoutDto(
    Guid Id,
    Guid WalletId,
    decimal Amount,
    decimal FeeAmount,
    decimal NetAmount,
    WithdrawalMethod Method,
    WithdrawalStatus Status,
    string? BankName,
    string? BankAccountNumber,
    string? EWalletNumber,
    string? ExternalReference,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? ProcessedAt,
    DateTime? CompletedAt,
    DateTime? FailedAt);

/// <summary>
/// Summary of payout for listings.
/// </summary>
public record PayoutSummaryDto(
    Guid Id,
    decimal Amount,
    decimal NetAmount,
    WithdrawalMethod Method,
    WithdrawalStatus Status,
    DateTime CreatedAt,
    DateTime? CompletedAt);

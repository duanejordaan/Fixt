using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// Immutable ledger entry for all financial movements.
/// Transactions are NEVER modified - only reversed via compensating transactions.
/// </summary>
public class Transaction : AuditableEntity
{
    /// <summary>
    /// Unique reference for idempotency.
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    public TransactionType Type { get; set; }

    /// <summary>
    /// Transaction amount (always positive, direction determined by type).
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Currency code (ZAR for South Africa).
    /// </summary>
    public string Currency { get; set; } = "ZAR";

    /// <summary>
    /// Human-readable description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Associated escrow account (for escrow transactions).
    /// </summary>
    public Guid? EscrowAccountId { get; set; }
    public EscrowAccount? EscrowAccount { get; set; }

    /// <summary>
    /// Associated wallet (for wallet transactions).
    /// </summary>
    public Guid? WalletId { get; set; }
    public Wallet? Wallet { get; set; }

    /// <summary>
    /// Associated milestone (for milestone releases).
    /// </summary>
    public Guid? MilestoneId { get; set; }
    public Milestone? Milestone { get; set; }

    /// <summary>
    /// Associated payout (for withdrawals/subcontractor payments).
    /// </summary>
    public Guid? PayoutId { get; set; }
    public Payout? Payout { get; set; }

    /// <summary>
    /// If this is a reversal, reference to original transaction.
    /// </summary>
    public Guid? ReversedTransactionId { get; set; }
    public Transaction? ReversedTransaction { get; set; }

    /// <summary>
    /// External payment provider reference.
    /// </summary>
    public string? ExternalReference { get; set; }

    /// <summary>
    /// Balance after this transaction (for reconciliation).
    /// </summary>
    public decimal? BalanceAfter { get; set; }

    /// <summary>
    /// Additional metadata as JSON.
    /// </summary>
    public string? Metadata { get; set; }
}

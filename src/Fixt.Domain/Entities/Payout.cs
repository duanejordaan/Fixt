using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// A payout from a tradie wallet to bank/eWallet or to a subcontractor.
/// All payouts are audited and linked to transactions.
/// </summary>
public class Payout : AuditableEntity
{
    /// <summary>
    /// Source wallet for this payout.
    /// </summary>
    public Guid WalletId { get; set; }
    public Wallet Wallet { get; set; } = null!;

    /// <summary>
    /// If paying a subcontractor, link to their profile.
    /// </summary>
    public Guid? SubcontractorProfileId { get; set; }
    public SubcontractorProfile? SubcontractorProfile { get; set; }

    /// <summary>
    /// Payout amount in ZAR.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Platform fee deducted (if applicable).
    /// </summary>
    public decimal FeeAmount { get; set; }

    /// <summary>
    /// Net amount after fees.
    /// </summary>
    public decimal NetAmount { get; set; }

    public WithdrawalMethod Method { get; set; }
    public WithdrawalStatus Status { get; set; } = WithdrawalStatus.Pending;

    /// <summary>
    /// Bank account details for EFT.
    /// </summary>
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? BankBranchCode { get; set; }
    public string? BankAccountHolderName { get; set; }

    /// <summary>
    /// Mobile number for eWallet.
    /// </summary>
    public string? EWalletNumber { get; set; }

    /// <summary>
    /// External payment provider reference.
    /// </summary>
    public string? ExternalReference { get; set; }

    /// <summary>
    /// Description/reason for payout.
    /// </summary>
    public string? Description { get; set; }

    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? FailedAt { get; set; }
    public string? FailureReason { get; set; }

    // Navigation properties
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

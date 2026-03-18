using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Tradie wallet. Receives released escrow funds and supports withdrawals.
/// All balance changes must be via ledger transactions.
/// </summary>
public class Wallet : AuditableEntity
{
    public Guid TradieProfileId { get; set; }
    public TradieProfile TradieProfile { get; set; } = null!;

    /// <summary>
    /// Available balance for withdrawal.
    /// This is a cached balance and must be reconciled with transactions.
    /// </summary>
    public decimal AvailableBalance { get; set; }

    /// <summary>
    /// Pending balance (funds being processed for withdrawal).
    /// </summary>
    public decimal PendingBalance { get; set; }

    /// <summary>
    /// Total lifetime earnings.
    /// </summary>
    public decimal TotalEarnings { get; set; }

    /// <summary>
    /// Total lifetime withdrawals.
    /// </summary>
    public decimal TotalWithdrawals { get; set; }

    /// <summary>
    /// Total paid to subcontractors.
    /// </summary>
    public decimal TotalSubcontractorPayouts { get; set; }

    /// <summary>
    /// Whether wallet is frozen by admin.
    /// </summary>
    public bool IsFrozen { get; set; }
    public string? FreezeReason { get; set; }
    public DateTime? FrozenAt { get; set; }
    public Guid? FrozenBy { get; set; }

    // Navigation properties
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Payout> Payouts { get; set; } = new List<Payout>();
}

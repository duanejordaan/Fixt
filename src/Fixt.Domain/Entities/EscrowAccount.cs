using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Escrow account for a job. Holds client funds until work is approved.
/// Platform NEVER treats escrow as tradie balance until explicitly released.
/// </summary>
public class EscrowAccount : AuditableEntity
{
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    /// <summary>
    /// Total amount required for the job (from accepted quote).
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Amount currently funded by client.
    /// </summary>
    public decimal FundedAmount { get; set; }

    /// <summary>
    /// Amount released to tradie wallet.
    /// </summary>
    public decimal ReleasedAmount { get; set; }

    /// <summary>
    /// Amount refunded to client.
    /// </summary>
    public decimal RefundedAmount { get; set; }

    /// <summary>
    /// Amount currently held (funded - released - refunded).
    /// This is a cached balance and must be reconciled with transactions.
    /// </summary>
    public decimal HeldAmount { get; set; }

    /// <summary>
    /// Whether escrow is fully funded.
    /// </summary>
    public bool IsFullyFunded => FundedAmount >= TotalAmount;

    /// <summary>
    /// Whether all funds have been disbursed.
    /// </summary>
    public bool IsClosed => HeldAmount == 0 && (ReleasedAmount + RefundedAmount) == FundedAmount;

    public DateTime? FullyFundedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Navigation properties
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

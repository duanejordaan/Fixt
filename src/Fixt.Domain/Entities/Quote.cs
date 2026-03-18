using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// A quote submitted by a tradie for a job.
/// </summary>
public class Quote : AuditableEntity
{
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    public Guid TradieProfileId { get; set; }
    public TradieProfile TradieProfile { get; set; } = null!;

    /// <summary>
    /// Total quoted amount in ZAR.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Detailed breakdown or description of the quote.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Estimated duration to complete the job.
    /// </summary>
    public string? EstimatedDuration { get; set; }

    /// <summary>
    /// Proposed start date.
    /// </summary>
    public DateTime? ProposedStartDate { get; set; }

    /// <summary>
    /// Quote validity period.
    /// </summary>
    public DateTime? ValidUntil { get; set; }

    /// <summary>
    /// Additional terms or conditions.
    /// </summary>
    public string? TermsAndConditions { get; set; }

    public QuoteStatus Status { get; set; } = QuoteStatus.Pending;
    public DateTime? AcceptedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public DateTime? WithdrawnAt { get; set; }

    /// <summary>
    /// Reason for rejection (if rejected).
    /// </summary>
    public string? RejectionReason { get; set; }

    // Navigation properties
    public ICollection<Milestone> ProposedMilestones { get; set; } = new List<Milestone>();
}

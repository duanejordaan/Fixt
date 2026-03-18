using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// A milestone within a job. Each milestone has an amount, status, and evidence.
/// Client approval is required to release milestone funds.
/// </summary>
public class Milestone : AuditableEntity
{
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    /// <summary>
    /// Optional link to the quote that proposed this milestone.
    /// </summary>
    public Guid? QuoteId { get; set; }
    public Quote? Quote { get; set; }

    /// <summary>
    /// Order/sequence of this milestone in the job.
    /// </summary>
    public int Order { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Amount allocated to this milestone in ZAR.
    /// </summary>
    public decimal Amount { get; set; }

    public MilestoneStatus Status { get; set; } = MilestoneStatus.Pending;

    /// <summary>
    /// Expected completion date.
    /// </summary>
    public DateTime? DueDate { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }

    /// <summary>
    /// Deadline for client to approve/reject after submission.
    /// If no action is taken by this date, the milestone is auto-approved.
    /// Set to SubmittedAt + 7 days when status changes to SubmittedForReview.
    /// </summary>
    public DateTime? AutoApprovalDeadline { get; set; }

    /// <summary>
    /// Whether this milestone was automatically approved due to client inaction.
    /// </summary>
    public bool IsAutoApproved { get; set; }

    /// <summary>
    /// Notes submitted by tradie with completion evidence.
    /// </summary>
    public string? CompletionNotes { get; set; }

    /// <summary>
    /// Reason for rejection (if rejected).
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// JSON array of evidence file URLs (photos, documents).
    /// </summary>
    public string? EvidenceUrls { get; set; }
}

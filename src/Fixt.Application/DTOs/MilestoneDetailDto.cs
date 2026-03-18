using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

/// <summary>
/// Full milestone details for lifecycle management.
/// </summary>
public record MilestoneDetailDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid? QuoteId,
    int Order,
    string Title,
    string Description,
    decimal Amount,
    MilestoneStatus Status,
    DateTime? DueDate,
    DateTime? StartedAt,
    DateTime? SubmittedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    DateTime? ReleasedAt,
    DateTime? AutoApprovalDeadline,
    bool IsAutoApproved,
    string? CompletionNotes,
    string? RejectionReason,
    IReadOnlyList<string>? EvidenceUrls,
    DateTime CreatedAt);

/// <summary>
/// Progress summary across all milestones for a job.
/// </summary>
public record MilestoneProgressDto(
    Guid JobId,
    int TotalMilestones,
    int PendingCount,
    int InProgressCount,
    int SubmittedCount,
    int ApprovedCount,
    int ReleasedCount,
    int RejectedCount,
    decimal TotalAmount,
    decimal ReleasedAmount,
    decimal PendingAmount,
    bool AllCompleted);

/// <summary>
/// Request for tradie to submit a milestone for client review.
/// </summary>
public record SubmitMilestoneRequest(
    /// <summary>
    /// Notes describing the completed work.
    /// </summary>
    string CompletionNotes,

    /// <summary>
    /// URLs of evidence files (photos, documents).
    /// </summary>
    IReadOnlyList<string>? EvidenceUrls = null);

/// <summary>
/// Request for client to approve a milestone and trigger escrow release.
/// </summary>
public record ApproveMilestoneRequest(
    /// <summary>
    /// Unique key for idempotency. Use format: "approve-{milestoneId}-{timestamp}" or UUID.
    /// </summary>
    string IdempotencyKey);

/// <summary>
/// Request for client to reject a milestone.
/// </summary>
public record RejectMilestoneRequest(
    /// <summary>
    /// Reason for rejection - required so the tradie knows what to fix.
    /// </summary>
    string Reason);

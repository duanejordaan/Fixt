namespace Fixt.Domain.Enums;

/// <summary>
/// Status of a job milestone.
/// </summary>
public enum MilestoneStatus
{
    /// <summary>
    /// Milestone defined but work not started.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Work is in progress on this milestone.
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Tradie has submitted for review with evidence.
    /// </summary>
    SubmittedForReview = 2,

    /// <summary>
    /// Client has approved, funds can be released.
    /// </summary>
    Approved = 3,

    /// <summary>
    /// Client has rejected, requires rework.
    /// </summary>
    Rejected = 4,

    /// <summary>
    /// Funds have been released to tradie wallet.
    /// </summary>
    Released = 5,

    /// <summary>
    /// Milestone is under dispute.
    /// </summary>
    Disputed = 6
}

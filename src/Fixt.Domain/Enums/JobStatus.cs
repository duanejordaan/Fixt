namespace Fixt.Domain.Enums;

/// <summary>
/// Lifecycle status of a job posting.
/// </summary>
public enum JobStatus
{
    /// <summary>
    /// Job has been created but not yet published.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Job is published and accepting quotes.
    /// </summary>
    Open = 1,

    /// <summary>
    /// A quote has been accepted, awaiting escrow funding.
    /// </summary>
    Accepted = 2,

    /// <summary>
    /// Escrow is funded, work is in progress.
    /// </summary>
    InProgress = 3,

    /// <summary>
    /// All milestones completed, awaiting final approval.
    /// </summary>
    PendingCompletion = 4,

    /// <summary>
    /// Job completed and all payments released.
    /// </summary>
    Completed = 5,

    /// <summary>
    /// Job cancelled before completion.
    /// </summary>
    Cancelled = 6,

    /// <summary>
    /// Job is under dispute resolution.
    /// </summary>
    Disputed = 7
}

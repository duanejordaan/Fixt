namespace Fixt.Domain.Enums;

/// <summary>
/// Types of notifications that can be sent to users.
/// </summary>
public enum NotificationType
{
    /// <summary>
    /// New job matching tradie's criteria was published.
    /// </summary>
    NewJob = 0,

    /// <summary>
    /// Client received a new quote on their job.
    /// </summary>
    QuoteReceived = 1,

    /// <summary>
    /// Tradie's quote was accepted by client.
    /// </summary>
    QuoteAccepted = 2,

    /// <summary>
    /// Tradie's quote was rejected by client.
    /// </summary>
    QuoteRejected = 3,

    /// <summary>
    /// New message received in a conversation.
    /// </summary>
    MessageReceived = 4,

    /// <summary>
    /// Client approved a milestone.
    /// </summary>
    MilestoneApproved = 5,

    /// <summary>
    /// Payment was released from escrow to wallet.
    /// </summary>
    PaymentReleased = 6,

    /// <summary>
    /// Job status has changed.
    /// </summary>
    JobStatusChanged = 7,

    /// <summary>
    /// General system notification.
    /// </summary>
    SystemNotification = 8,

    /// <summary>
    /// Tradie has submitted a milestone for client review.
    /// </summary>
    MilestoneSubmitted = 9,

    /// <summary>
    /// Client has rejected a milestone submission.
    /// </summary>
    MilestoneRejected = 10,

    /// <summary>
    /// Tradie has started work on a milestone.
    /// </summary>
    MilestoneStarted = 11,

    /// <summary>
    /// Milestone was automatically approved after 7-day deadline.
    /// </summary>
    MilestoneAutoApproved = 12
}

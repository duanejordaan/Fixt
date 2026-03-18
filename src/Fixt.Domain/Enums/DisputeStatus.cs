namespace Fixt.Domain.Enums;

/// <summary>
/// Status of a dispute.
/// </summary>
public enum DisputeStatus
{
    Open = 0,
    UnderReview = 1,
    AwaitingResponse = 2,
    Resolved = 3,
    Escalated = 4,
    Closed = 5
}

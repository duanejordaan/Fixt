namespace Fixt.Domain.Enums;

/// <summary>
/// Status of a quote submitted by a tradie.
/// </summary>
public enum QuoteStatus
{
    /// <summary>
    /// Quote submitted, awaiting client review.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Client has accepted this quote.
    /// </summary>
    Accepted = 1,

    /// <summary>
    /// Client has rejected this quote.
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Quote withdrawn by tradie.
    /// </summary>
    Withdrawn = 3,

    /// <summary>
    /// Quote expired (job closed or another quote accepted).
    /// </summary>
    Expired = 4
}

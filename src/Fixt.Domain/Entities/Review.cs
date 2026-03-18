using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Review for a completed job. Only completed jobs with escrow transactions can be reviewed.
/// Reviews are tied to real escrow transactions for trust.
/// </summary>
public class Review : AuditableEntity
{
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    /// <summary>
    /// The client leaving the review.
    /// </summary>
    public Guid ClientProfileId { get; set; }
    public ClientProfile ClientProfile { get; set; } = null!;

    /// <summary>
    /// The tradie being reviewed.
    /// </summary>
    public Guid TradieProfileId { get; set; }
    public TradieProfile TradieProfile { get; set; } = null!;

    /// <summary>
    /// Overall rating (1-5 stars).
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Quality of work rating (1-5).
    /// </summary>
    public int? QualityRating { get; set; }

    /// <summary>
    /// Communication rating (1-5).
    /// </summary>
    public int? CommunicationRating { get; set; }

    /// <summary>
    /// Timeliness rating (1-5).
    /// </summary>
    public int? TimelinessRating { get; set; }

    /// <summary>
    /// Value for money rating (1-5).
    /// </summary>
    public int? ValueRating { get; set; }

    /// <summary>
    /// Written review text.
    /// </summary>
    public string? Comment { get; set; }

    /// <summary>
    /// Whether the client would recommend this tradie.
    /// </summary>
    public bool? WouldRecommend { get; set; }

    /// <summary>
    /// Tradie's response to the review.
    /// </summary>
    public string? TradieResponse { get; set; }
    public DateTime? TradieRespondedAt { get; set; }

    /// <summary>
    /// Whether review is visible (can be hidden by admin if inappropriate).
    /// </summary>
    public bool IsVisible { get; set; } = true;
}

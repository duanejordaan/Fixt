using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// A job posting created by a client.
/// Jobs go through a defined lifecycle from posting to completion.
/// </summary>
public class Job : AuditableEntity
{
    public Guid ClientProfileId { get; set; }
    public ClientProfile ClientProfile { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Trade/service category for the job.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Job location details.
    /// </summary>
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string? PostalCode { get; set; }

    /// <summary>
    /// Geocoded location from Google Places API.
    /// </summary>
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? GooglePlaceId { get; set; }

    /// <summary>
    /// Client's budget range (optional).
    /// </summary>
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }

    /// <summary>
    /// Preferred start date.
    /// </summary>
    public DateTime? PreferredStartDate { get; set; }

    /// <summary>
    /// Job urgency level.
    /// </summary>
    public string? Urgency { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    /// <summary>
    /// The accepted quote for this job.
    /// </summary>
    public Guid? AcceptedQuoteId { get; set; }
    public Quote? AcceptedQuote { get; set; }

    // Navigation properties
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
    public EscrowAccount? EscrowAccount { get; set; }
    public Review? Review { get; set; }
    public Dispute? Dispute { get; set; }
}

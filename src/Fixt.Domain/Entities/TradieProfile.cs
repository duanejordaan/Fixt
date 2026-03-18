using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// Profile for licensed tradies (service providers).
/// Tradies receive jobs, manage subcontractors, and are 100% accountable for work.
/// </summary>
public class TradieProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>
    /// Business/trading name.
    /// </summary>
    public string BusinessName { get; set; } = string.Empty;

    /// <summary>
    /// Business registration number (CIPC).
    /// </summary>
    public string? RegistrationNumber { get; set; }

    /// <summary>
    /// Primary trade/service category.
    /// </summary>
    public string PrimaryTrade { get; set; } = string.Empty;

    /// <summary>
    /// Additional trades/services offered.
    /// </summary>
    public string? AdditionalTrades { get; set; }

    /// <summary>
    /// Years of experience in the trade.
    /// </summary>
    public int YearsExperience { get; set; }

    /// <summary>
    /// Business description and service offerings.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Service area coverage.
    /// </summary>
    public string? ServiceAreas { get; set; }

    /// <summary>
    /// Verification status for platform trust.
    /// </summary>
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.NotSubmitted;
    public DateTime? VerifiedAt { get; set; }
    public Guid? VerifiedBy { get; set; }

    /// <summary>
    /// KYC status for withdrawals.
    /// </summary>
    public VerificationStatus KycStatus { get; set; } = VerificationStatus.NotSubmitted;
    public DateTime? KycVerifiedAt { get; set; }

    /// <summary>
    /// Average rating from completed jobs.
    /// </summary>
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public int CompletedJobs { get; set; }

    // Navigation properties
    public Wallet? Wallet { get; set; }
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
    public ICollection<SubcontractorProfile> Subcontractors { get; set; } = new List<SubcontractorProfile>();
}

using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// Dispute raised on a job. Disputes freeze relevant escrow and require admin resolution.
/// </summary>
public class Dispute : AuditableEntity
{
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    /// <summary>
    /// User who raised the dispute.
    /// </summary>
    public Guid RaisedByUserId { get; set; }
    public User RaisedByUser { get; set; } = null!;

    /// <summary>
    /// Dispute category.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the dispute.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Desired resolution from the complainant.
    /// </summary>
    public string? DesiredResolution { get; set; }

    /// <summary>
    /// JSON array of evidence file URLs.
    /// </summary>
    public string? EvidenceUrls { get; set; }

    public DisputeStatus Status { get; set; } = DisputeStatus.Open;

    /// <summary>
    /// Admin assigned to resolve the dispute.
    /// </summary>
    public Guid? AssignedToAdminId { get; set; }
    public User? AssignedToAdmin { get; set; }

    public DateTime? AssignedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Resolution outcome.
    /// </summary>
    public string? Resolution { get; set; }

    /// <summary>
    /// Resolution notes from admin.
    /// </summary>
    public string? ResolutionNotes { get; set; }
}

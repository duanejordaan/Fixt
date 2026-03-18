using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Profile for users acting as clients.
/// Clients post jobs, fund escrow, approve milestones, and release payments.
/// </summary>
public class ClientProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>
    /// Optional company name for business clients.
    /// </summary>
    public string? CompanyName { get; set; }

    /// <summary>
    /// Primary address for service delivery.
    /// </summary>
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Province { get; set; }
    public string? PostalCode { get; set; }

    /// <summary>
    /// Preferred contact method.
    /// </summary>
    public string? PreferredContactMethod { get; set; }

    // Navigation properties
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}

using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Core user entity. A user can have multiple role-based profiles.
/// Authentication is handled separately via ASP.NET Core Identity.
/// </summary>
public class User : AuditableEntity
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public bool EmailConfirmed { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Navigation properties
    public ClientProfile? ClientProfile { get; set; }
    public TradieProfile? TradieProfile { get; set; }
    public SubcontractorProfile? SubcontractorProfile { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}

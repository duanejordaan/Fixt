namespace Fixt.Domain.Enums;

/// <summary>
/// Core user roles as defined in the PRD.
/// Users can have multiple profiles but each profile type maps to a role.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Posts jobs, funds escrow, approves milestones, releases payments.
    /// </summary>
    Client = 1,

    /// <summary>
    /// Licensed service provider. Receives jobs, submits quotes, 
    /// manages subcontractors, receives escrow funds into wallet.
    /// </summary>
    Tradie = 2,

    /// <summary>
    /// Not licensed. Invited by tradie, completes assigned tasks,
    /// receives payments from tradie wallet. Never interacts with client.
    /// </summary>
    Subcontractor = 3,

    /// <summary>
    /// Platform administrator. Verifies tradies, oversees escrow,
    /// resolves disputes, approves withdrawals, freezes accounts.
    /// </summary>
    Admin = 99
}

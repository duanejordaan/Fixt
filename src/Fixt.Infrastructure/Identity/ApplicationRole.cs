using Microsoft.AspNetCore.Identity;

namespace Fixt.Infrastructure.Identity;

/// <summary>
/// Application role for ASP.NET Core Identity.
/// </summary>
public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole() : base()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
    }

    public string? Description { get; set; }
}

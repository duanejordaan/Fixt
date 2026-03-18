namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service to access current authenticated user information.
/// </summary>
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    bool IsInRole(string role);
}

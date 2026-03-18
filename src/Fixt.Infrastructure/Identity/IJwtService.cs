using System.Security.Claims;

namespace Fixt.Infrastructure.Identity;

/// <summary>
/// JWT token service interface.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generate an access token for the user.
    /// </summary>
    string GenerateAccessToken(ApplicationUser user, IEnumerable<string> roles);

    /// <summary>
    /// Generate a cryptographically secure refresh token.
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Extract claims principal from an expired access token.
    /// </summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

    /// <summary>
    /// Get the access token expiration time.
    /// </summary>
    DateTime GetAccessTokenExpiration();

    /// <summary>
    /// Get the refresh token expiration time.
    /// </summary>
    DateTime GetRefreshTokenExpiration();
}

using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// Refresh token for JWT authentication.
/// Supports token rotation - each refresh issues a new token and revokes the old one.
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    
    /// <summary>
    /// The hashed refresh token value.
    /// </summary>
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// When the token expires.
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// When the token was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// IP address of the client that created this token.
    /// </summary>
    public string? CreatedByIp { get; set; }
    
    /// <summary>
    /// When the token was revoked (if revoked).
    /// </summary>
    public DateTime? RevokedAt { get; set; }
    
    /// <summary>
    /// IP address of the client that revoked this token.
    /// </summary>
    public string? RevokedByIp { get; set; }
    
    /// <summary>
    /// The token that replaced this one (for rotation tracking).
    /// </summary>
    public string? ReplacedByToken { get; set; }
    
    /// <summary>
    /// Reason for revocation.
    /// </summary>
    public string? ReasonRevoked { get; set; }
    
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt != null;
    public bool IsActive => !IsRevoked && !IsExpired;
}

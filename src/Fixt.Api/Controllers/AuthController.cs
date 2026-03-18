using System.Security.Claims;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Authentication endpoints for user registration, login, and token management.
/// Uses HttpOnly cookies for secure JWT storage (XSS-proof).
/// </summary>
public class AuthController : ApiController
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    private const string AccessTokenCookieName = "fixt_token";
    private const string RefreshTokenCookieName = "fixt_refresh_token";

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(
            new RegisterRequest(
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName,
                request.PhoneNumber),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new ErrorResponse(result.Error!));
        }

        SetAuthCookies(result.Value!);
        return Ok(ToAuthResponse(result.Value!));
    }

    /// <summary>
    /// Login with email and password.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(
            new LoginRequest(request.Email, request.Password),
            cancellationToken);

        if (result.IsFailure)
        {
            return Unauthorized(new ErrorResponse(result.Error!));
        }

        SetAuthCookies(result.Value!);
        return Ok(ToAuthResponse(result.Value!));
    }

    /// <summary>
    /// Refresh access token using refresh token from HttpOnly cookie.
    /// Also accepts refresh token in request body for backward compatibility.
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenDto? request = null,
        CancellationToken cancellationToken = default)
    {
        // Prefer cookie-based refresh token, fall back to body for backward compat
        var refreshToken = Request.Cookies[RefreshTokenCookieName] ?? request?.RefreshToken;

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Unauthorized(new ErrorResponse("Refresh token not found."));
        }

        var result = await _authService.RefreshTokenAsync(refreshToken, cancellationToken);

        if (result.IsFailure)
        {
            ClearAuthCookies();
            return Unauthorized(new ErrorResponse(result.Error!));
        }

        SetAuthCookies(result.Value!);
        return Ok(ToAuthResponse(result.Value!));
    }

    /// <summary>
    /// Logout and revoke refresh tokens. Clears auth cookies.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            ClearAuthCookies();
            return Unauthorized(new ErrorResponse("User not found."));
        }

        await _authService.LogoutAsync(userId.Value, cancellationToken);
        ClearAuthCookies();
        return Ok(new { message = "Logged out successfully." });
    }

    /// <summary>
    /// Change password for authenticated user.
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(new ErrorResponse("User not found."));
        }

        var result = await _authService.ChangePasswordAsync(
            userId.Value,
            new ChangePasswordRequest(request.CurrentPassword, request.NewPassword),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(new { message = "Password changed successfully." });
    }

    /// <summary>
    /// Request password reset email.
    /// </summary>
    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request, CancellationToken cancellationToken)
    {
        // Always return success to prevent email enumeration
        await _authService.RequestPasswordResetAsync(request.Email, cancellationToken);
        return Ok(new { message = "If the email exists, a password reset link has been sent." });
    }

    /// <summary>
    /// Reset password with token from email.
    /// </summary>
    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.ResetPasswordAsync(
            new ResetPasswordRequest(request.Email, request.Token, request.NewPassword),
            cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(new { message = "Password reset successfully." });
    }

    /// <summary>
    /// Confirm email address with token.
    /// </summary>
    [HttpGet("confirm-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmEmail(
        [FromQuery] string userId,
        [FromQuery] string token,
        CancellationToken cancellationToken)
    {
        var result = await _authService.ConfirmEmailAsync(userId, token, cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(new { message = "Email confirmed successfully." });
    }

    /// <summary>
    /// Get current user info (authenticated).
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserInfoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var email = User.FindFirstValue(ClaimTypes.Email);
        var firstName = User.FindFirstValue(ClaimTypes.GivenName);
        var lastName = User.FindFirstValue(ClaimTypes.Surname);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);

        return Ok(new UserInfoResponse(
            userId ?? Guid.Empty,
            email ?? string.Empty,
            firstName ?? string.Empty,
            lastName ?? string.Empty,
            roles));
    }

    #region Private Methods

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    private void SetAuthCookies(AuthResult authResult)
    {
        var isProduction = !HttpContext.RequestServices
            .GetRequiredService<IWebHostEnvironment>().IsDevelopment();

        var accessCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isProduction,
            SameSite = SameSiteMode.Strict,
            Expires = authResult.AccessTokenExpiry,
            Path = "/api"
        };

        var refreshCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isProduction,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            Path = "/api/auth"
        };

        Response.Cookies.Append(AccessTokenCookieName, authResult.AccessToken, accessCookieOptions);
        Response.Cookies.Append(RefreshTokenCookieName, authResult.RefreshToken, refreshCookieOptions);
    }

    private void ClearAuthCookies()
    {
        var expiredOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !HttpContext.RequestServices
                .GetRequiredService<IWebHostEnvironment>().IsDevelopment(),
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(-1)
        };

        Response.Cookies.Append(AccessTokenCookieName, string.Empty,
            new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddDays(-1), Path = "/api" });
        Response.Cookies.Append(RefreshTokenCookieName, string.Empty,
            new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddDays(-1), Path = "/api/auth" });
    }

    private static AuthResponse ToAuthResponse(AuthResult result) => new(
        result.UserId,
        result.Email,
        result.FirstName,
        result.LastName,
        result.AccessToken,
        result.RefreshToken,
        result.AccessTokenExpiry,
        result.Roles);

    #endregion
}

#region DTOs

public record RegisterDto(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber);

public record LoginDto(
    string Email,
    string Password);

public record RefreshTokenDto(
    string? RefreshToken = null);

public record ChangePasswordDto(
    string CurrentPassword,
    string NewPassword);

public record ForgotPasswordDto(
    string Email);

public record ResetPasswordDto(
    string Email,
    string Token,
    string NewPassword);

public record AuthResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiry,
    IEnumerable<string> Roles);

public record UserInfoResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    IEnumerable<string> Roles);

public record ErrorResponse(string Message);

#endregion

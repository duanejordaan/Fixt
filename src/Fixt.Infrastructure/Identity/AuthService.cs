using System.Security.Cryptography;
using System.Text;
using Fixt.Application.Common;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Fixt.Infrastructure.Identity;

/// <summary>
/// Authentication service implementation using ASP.NET Core Identity and JWT.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IDomainUserService _domainUserService;
    private readonly IEmailService _emailService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        IRefreshTokenRepository refreshTokenRepository,
        IDomainUserService domainUserService,
        IEmailService emailService,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _refreshTokenRepository = refreshTokenRepository;
        _domainUserService = domainUserService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<AuthResult>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        // Check if email already exists
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
        {
            return Result.Failure<AuthResult>("An account with this email already exists.");
        }

        // Create Identity user
        var applicationUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(applicationUser, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogWarning("User registration failed: {Errors}", errors);
            return Result.Failure<AuthResult>(errors);
        }

        // Create corresponding domain User entity
        await _domainUserService.CreateDomainUserAsync(
            applicationUser.Id,
            request.Email,
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            cancellationToken);

        // Assign default role (Client)
        await _userManager.AddToRoleAsync(applicationUser, "Client");

        // Generate tokens
        var roles = await _userManager.GetRolesAsync(applicationUser);
        var accessToken = _jwtService.GenerateAccessToken(applicationUser, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Save refresh token
        await SaveRefreshTokenAsync(applicationUser.Id, refreshToken, null, cancellationToken);

        // Send email confirmation (fire and forget)
        _ = SendEmailConfirmationAsync(applicationUser);

        _logger.LogInformation("User registered successfully: {Email}", request.Email);

        return Result.Success(new AuthResult(
            applicationUser.Id,
            applicationUser.Email!,
            applicationUser.FirstName,
            applicationUser.LastName,
            accessToken,
            refreshToken,
            _jwtService.GetAccessTokenExpiration(),
            roles
        ));
    }

    public async Task<Result<AuthResult>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Result.Failure<AuthResult>("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Result.Failure<AuthResult>("Account is deactivated. Please contact support.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        
        if (signInResult.IsLockedOut)
        {
            _logger.LogWarning("User account locked out: {Email}", request.Email);
            return Result.Failure<AuthResult>("Account is locked out. Please try again later.");
        }

        if (!signInResult.Succeeded)
        {
            return Result.Failure<AuthResult>("Invalid email or password.");
        }

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        // Update domain user last login
        await _domainUserService.UpdateLastLoginAsync(user.Id, cancellationToken);

        // Generate tokens
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Revoke old refresh tokens and save new one
        await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id, "Login - new session", null, cancellationToken);
        await SaveRefreshTokenAsync(user.Id, refreshToken, null, cancellationToken);

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);

        return Result.Success(new AuthResult(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            accessToken,
            refreshToken,
            _jwtService.GetAccessTokenExpiration(),
            roles
        ));
    }

    public async Task<Result<AuthResult>> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var hashedToken = HashToken(refreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenAsync(hashedToken, cancellationToken);

        if (storedToken == null)
        {
            return Result.Failure<AuthResult>("Invalid refresh token.");
        }

        if (!storedToken.IsActive)
        {
            // Token reuse detected - revoke all tokens for security
            await _refreshTokenRepository.RevokeAllUserTokensAsync(storedToken.UserId, "Token reuse detected", null, cancellationToken);
            _logger.LogWarning("Refresh token reuse detected for user: {UserId}", storedToken.UserId);
            return Result.Failure<AuthResult>("Invalid refresh token.");
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId.ToString());
        if (user == null || !user.IsActive)
        {
            return Result.Failure<AuthResult>("User not found or deactivated.");
        }

        // Rotate tokens - revoke old one
        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.ReasonRevoked = "Rotated";
        
        var newRefreshToken = _jwtService.GenerateRefreshToken();
        storedToken.ReplacedByToken = HashToken(newRefreshToken);
        
        _refreshTokenRepository.Update(storedToken);

        // Save new token
        await SaveRefreshTokenAsync(user.Id, newRefreshToken, null, cancellationToken);

        // Generate new access token
        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = _jwtService.GenerateAccessToken(user, roles);

        return Result.Success(new AuthResult(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            accessToken,
            newRefreshToken,
            _jwtService.GetAccessTokenExpiration(),
            roles
        ));
    }

    public async Task<Result> LogoutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, "Logout", null, cancellationToken);
        _logger.LogInformation("User logged out: {UserId}", userId);
        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return Result.Failure("User not found.");
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(errors);
        }

        // Revoke all refresh tokens on password change
        await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, "Password changed", null, cancellationToken);

        _logger.LogInformation("Password changed for user: {UserId}", userId);
        return Result.Success();
    }

    public async Task<Result> RequestPasswordResetAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            // Don't reveal that the user doesn't exist
            return Result.Success();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        
        // Send password reset email
        var resetLink = $"https://app.fixt.co.za/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
        
        await _emailService.SendEmailAsync(
            email,
            "Reset Your Password",
            $"<p>Click <a href=\"{resetLink}\">here</a> to reset your password.</p><p>If you didn't request this, please ignore this email.</p>",
            cancellationToken);

        _logger.LogInformation("Password reset requested for: {Email}", email);
        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
        {
            return Result.Failure("Invalid request.");
        }

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(errors);
        }

        // Revoke all refresh tokens
        await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id, "Password reset", null, cancellationToken);

        _logger.LogInformation("Password reset completed for: {Email}", request.Email);
        return Result.Success();
    }

    public async Task<Result> ConfirmEmailAsync(string userId, string token, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Failure("User not found.");
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(errors);
        }

        // Update domain user
        await _domainUserService.ConfirmEmailAsync(user.Id, cancellationToken);

        _logger.LogInformation("Email confirmed for user: {UserId}", userId);
        return Result.Success();
    }

    #region Private Methods

    private async Task SaveRefreshTokenAsync(Guid userId, string token, string? ipAddress, CancellationToken cancellationToken)
    {
        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = HashToken(token),
            ExpiresAt = _jwtService.GetRefreshTokenExpiration(),
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress
        };

        await _refreshTokenRepository.AddAndSaveAsync(refreshToken, cancellationToken);
    }

    private static string HashToken(string token)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }

    private async Task SendEmailConfirmationAsync(ApplicationUser user)
    {
        try
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmLink = $"https://app.fixt.co.za/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";
            
            await _emailService.SendEmailAsync(
                user.Email!,
                "Confirm Your Email",
                $"<p>Welcome to Fixt! Click <a href=\"{confirmLink}\">here</a> to confirm your email address.</p>");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email confirmation to {Email}", user.Email);
        }
    }

    #endregion
}

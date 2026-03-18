namespace Fixt.Application.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    bool IsActive,
    bool EmailConfirmed,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    bool HasClientProfile,
    bool HasTradieProfile,
    bool HasSubcontractorProfile);

public record UserSummaryDto(
    Guid Id,
    string FullName,
    string Email);

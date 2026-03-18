namespace Fixt.Application.DTOs;

public record ClientProfileDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string? CompanyName,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? PreferredContactMethod,
    DateTime CreatedAt);

public record CreateClientProfileRequest(
    string? CompanyName,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? PreferredContactMethod);

public record UpdateClientProfileRequest(
    string? CompanyName,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? PreferredContactMethod);

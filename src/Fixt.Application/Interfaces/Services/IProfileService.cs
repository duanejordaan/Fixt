using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing user profiles (Client, Tradie, Subcontractor).
/// </summary>
public interface IProfileService
{
    // Client Profile
    Task<Result<ClientProfileDto>> CreateClientProfileAsync(
        Guid userId,
        CreateClientProfileRequest request,
        CancellationToken cancellationToken = default);
    
    Task<Result<ClientProfileDto>> GetClientProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    
    Task<Result<ClientProfileDto>> UpdateClientProfileAsync(
        Guid userId,
        UpdateClientProfileRequest request,
        CancellationToken cancellationToken = default);

    // Tradie Profile
    Task<Result<TradieProfileDto>> CreateTradieProfileAsync(
        Guid userId,
        CreateTradieProfileRequest request,
        CancellationToken cancellationToken = default);
    
    Task<Result<TradieProfileDto>> GetTradieProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    
    Task<Result<TradieProfileDto>> GetTradieProfileByIdAsync(
        Guid profileId,
        CancellationToken cancellationToken = default);
    
    Task<Result<TradieProfileDto>> UpdateTradieProfileAsync(
        Guid userId,
        UpdateTradieProfileRequest request,
        CancellationToken cancellationToken = default);
    
    Task<Result<PagedResult<TradieProfileSummaryDto>>> SearchTradieProfilesAsync(
        string? trade,
        string? location,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    // Subcontractor Profile
    Task<Result<SubcontractorProfileDto>> CreateSubcontractorProfileAsync(
        Guid userId,
        CreateSubcontractorProfileRequest request,
        CancellationToken cancellationToken = default);
    
    Task<Result<SubcontractorProfileDto>> GetSubcontractorProfileByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
    
    Task<Result<SubcontractorProfileDto>> UpdateSubcontractorProfileAsync(
        Guid userId,
        UpdateSubcontractorProfileRequest request,
        CancellationToken cancellationToken = default);
}

using System.Security.Claims;
using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Profile management endpoints for Client, Tradie, and Subcontractor profiles.
/// </summary>
public class ProfilesController : ApiController
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfilesController> _logger;

    public ProfilesController(IProfileService profileService, ILogger<ProfilesController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    #region Client Profile Endpoints

    /// <summary>
    /// Create client profile for authenticated user.
    /// </summary>
    [HttpPost("client")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(ClientProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateClientProfile(
        [FromBody] CreateClientProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.CreateClientProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get current user's client profile.
    /// </summary>
    [HttpGet("client/me")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(ClientProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyClientProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.GetClientProfileByUserIdAsync(userId.Value, cancellationToken);
        
        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Update current user's client profile.
    /// </summary>
    [HttpPut("client")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(ClientProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateClientProfile(
        [FromBody] UpdateClientProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.UpdateClientProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return result.Error!.Contains("not found") 
                ? NotFound(new ErrorResponse(result.Error!)) 
                : BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    #endregion

    #region Tradie Profile Endpoints

    /// <summary>
    /// Create tradie profile for authenticated user.
    /// </summary>
    [HttpPost("tradie")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(TradieProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTradieProfile(
        [FromBody] CreateTradieProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.CreateTradieProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get current user's tradie profile.
    /// </summary>
    [HttpGet("tradie/me")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(TradieProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyTradieProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.GetTradieProfileByUserIdAsync(userId.Value, cancellationToken);
        
        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Update current user's tradie profile.
    /// </summary>
    [HttpPut("tradie")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(TradieProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTradieProfile(
        [FromBody] UpdateTradieProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.UpdateTradieProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return result.Error!.Contains("not found") 
                ? NotFound(new ErrorResponse(result.Error!)) 
                : BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get public tradie profile by ID.
    /// </summary>
    [HttpGet("tradie/{id:guid}")]
    [ProducesResponseType(typeof(TradieProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTradieProfile(Guid id, CancellationToken cancellationToken)
    {
        var result = await _profileService.GetTradieProfileByIdAsync(id, cancellationToken);
        
        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Search/list public tradie profiles.
    /// </summary>
    [HttpGet("tradie")]
    [ProducesResponseType(typeof(PagedResult<TradieProfileSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchTradieProfiles(
        [FromQuery] string? trade,
        [FromQuery] string? location,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _profileService.SearchTradieProfilesAsync(trade, location, page, pageSize, cancellationToken);
        return Ok(result.Value);
    }

    #endregion

    #region Subcontractor Profile Endpoints

    /// <summary>
    /// Create subcontractor profile for authenticated user.
    /// </summary>
    [HttpPost("subcontractor")]
    [Authorize]
    [ProducesResponseType(typeof(SubcontractorProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSubcontractorProfile(
        [FromBody] CreateSubcontractorProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.CreateSubcontractorProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get current user's subcontractor profile.
    /// </summary>
    [HttpGet("subcontractor/me")]
    [Authorize]
    [ProducesResponseType(typeof(SubcontractorProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMySubcontractorProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.GetSubcontractorProfileByUserIdAsync(userId.Value, cancellationToken);
        
        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Update current user's subcontractor profile.
    /// </summary>
    [HttpPut("subcontractor")]
    [Authorize]
    [ProducesResponseType(typeof(SubcontractorProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSubcontractorProfile(
        [FromBody] UpdateSubcontractorProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _profileService.UpdateSubcontractorProfileAsync(userId.Value, request, cancellationToken);
        
        if (result.IsFailure)
            return result.Error!.Contains("not found") 
                ? NotFound(new ErrorResponse(result.Error!)) 
                : BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    #endregion

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

using System.Security.Claims;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Milestone lifecycle management endpoints.
/// Handles starting, submitting, approving, and rejecting milestones.
/// Approval triggers partial escrow release to tradie wallet.
/// </summary>
public class MilestoneController : ApiController
{
    private readonly IMilestoneService _milestoneService;
    private readonly ILogger<MilestoneController> _logger;

    public MilestoneController(IMilestoneService milestoneService, ILogger<MilestoneController> logger)
    {
        _milestoneService = milestoneService;
        _logger = logger;
    }

    /// <summary>
    /// Get all milestones for a job, ordered by sequence.
    /// Accessible to the job's client and the accepted tradie.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/milestones")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<MilestoneDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMilestones(Guid jobId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _milestoneService.GetMilestonesByJobIdAsync(userId.Value, jobId, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get milestone progress summary for a job.
    /// Returns counts and amounts across all milestones.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/milestones/progress")]
    [Authorize]
    [ProducesResponseType(typeof(MilestoneProgressDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMilestoneProgress(Guid jobId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _milestoneService.GetMilestoneProgressAsync(userId.Value, jobId, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a single milestone by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(MilestoneDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMilestone(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _milestoneService.GetMilestoneByIdAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Tradie marks a milestone as started.
    /// Enforces sequential ordering - previous milestone must be completed first.
    /// </summary>
    [HttpPost("{id:guid}/start")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(MilestoneDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartMilestone(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Milestone start requested for {MilestoneId} by user {UserId}",
            id, userId);

        var result = await _milestoneService.StartMilestoneAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Tradie submits a milestone for client review with evidence.
    /// Sets a 7-day auto-approval deadline. If the client takes no action within 7 days,
    /// the milestone is automatically approved and funds are released.
    /// </summary>
    [HttpPost("{id:guid}/submit")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(MilestoneDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitMilestone(
        Guid id,
        [FromBody] SubmitMilestoneRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Milestone submit requested for {MilestoneId} by user {UserId}",
            id, userId);

        var result = await _milestoneService.SubmitMilestoneAsync(userId.Value, id, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Client approves a milestone, triggering partial escrow release to tradie wallet.
    /// This is an idempotent financial operation with ledger-based tracking.
    /// </summary>
    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(MilestoneDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveMilestone(
        Guid id,
        [FromBody] ApproveMilestoneRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Milestone approval requested for {MilestoneId} by user {UserId} with idempotency key {IdempotencyKey}",
            id, userId, request.IdempotencyKey);

        var result = await _milestoneService.ApproveMilestoneAsync(userId.Value, id, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Client rejects a milestone with a reason.
    /// The tradie can then rework and re-submit the milestone.
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(MilestoneDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectMilestone(
        Guid id,
        [FromBody] RejectMilestoneRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Milestone rejection requested for {MilestoneId} by user {UserId}",
            id, userId);

        var result = await _milestoneService.RejectMilestoneAsync(userId.Value, id, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

using System.Security.Claims;
using Fixt.Api.Filters;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Escrow management endpoints.
/// Handles funding, releasing, and refunding escrow for jobs.
/// </summary>
public class EscrowController : ApiController
{
    private readonly IEscrowService _escrowService;
    private readonly ILogger<EscrowController> _logger;

    public EscrowController(IEscrowService escrowService, ILogger<EscrowController> logger)
    {
        _escrowService = escrowService;
        _logger = logger;
    }

    /// <summary>
    /// Get escrow details for a job.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/escrow")]
    [Authorize]
    [ProducesResponseType(typeof(EscrowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEscrow(Guid jobId, CancellationToken cancellationToken)
    {
        var result = await _escrowService.GetEscrowByJobIdAsync(jobId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get escrow transaction history for a job.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/escrow/transactions")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<EscrowTransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEscrowTransactions(Guid jobId, CancellationToken cancellationToken)
    {
        var result = await _escrowService.GetEscrowTransactionsAsync(jobId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Initiate escrow funding for a job. Client only.
    /// Returns payment provider redirect URL.
    /// </summary>
    [HttpPost("/api/jobs/{jobId:guid}/escrow/fund")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(FundEscrowResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FundEscrow(
        Guid jobId,
        [FromBody] FundEscrowRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Escrow funding initiated for job {JobId} by user {UserId} with idempotency key {IdempotencyKey}",
            jobId, userId, request.IdempotencyKey);

        var result = await _escrowService.InitiateFundingAsync(userId.Value, jobId, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Confirm escrow funding (webhook callback from payment provider).
    /// Secured via HMAC-SHA256 signature verification.
    /// </summary>
    [HttpPost("/api/webhooks/escrow/funded")]
    [AllowAnonymous]
    [VerifyWebhookSignature]
    [ProducesResponseType(typeof(EscrowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmFunding(
        [FromBody] ConfirmFundingRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Escrow funding confirmation received for job {JobId}, external ref: {ExternalReference}",
            request.JobId, request.ExternalReference);

        var result = await _escrowService.ConfirmFundingAsync(
            request.JobId,
            request.ExternalReference,
            request.Amount,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Release escrow funds to tradie wallet. Client only.
    /// </summary>
    [HttpPost("/api/jobs/{jobId:guid}/escrow/release")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(ReleaseEscrowResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReleaseEscrow(
        Guid jobId,
        [FromBody] ReleaseEscrowRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Escrow release initiated for job {JobId} by user {UserId}, amount: {Amount}, idempotency key: {IdempotencyKey}",
            jobId, userId, request.Amount ?? 0, request.IdempotencyKey);

        var result = await _escrowService.ReleaseToWalletAsync(userId.Value, jobId, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Refund escrow funds to client.
    /// </summary>
    [HttpPost("/api/jobs/{jobId:guid}/escrow/refund")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(EscrowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RefundEscrow(
        Guid jobId,
        [FromBody] RefundEscrowRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Escrow refund initiated for job {JobId} by user {UserId}, idempotency key: {IdempotencyKey}",
            jobId, userId, request.IdempotencyKey);

        var result = await _escrowService.RefundToClientAsync(userId.Value, jobId, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Check if escrow is fully funded for a job.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/escrow/status")]
    [Authorize]
    [ProducesResponseType(typeof(EscrowStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEscrowStatus(Guid jobId, CancellationToken cancellationToken)
    {
        var escrowResult = await _escrowService.GetEscrowByJobIdAsync(jobId, cancellationToken);
        if (escrowResult.IsFailure)
            return NotFound(new ErrorResponse(escrowResult.Error!));

        var escrow = escrowResult.Value!;
        return Ok(new EscrowStatusResponse(
            escrow.Id,
            escrow.IsFullyFunded,
            escrow.IsClosed,
            escrow.TotalAmount,
            escrow.FundedAmount,
            escrow.HeldAmount,
            escrow.ReleasedAmount));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

#region Request/Response DTOs

public record ConfirmFundingRequest(
    Guid JobId,
    string ExternalReference,
    decimal Amount);

public record EscrowStatusResponse(
    Guid EscrowId,
    bool IsFullyFunded,
    bool IsClosed,
    decimal TotalAmount,
    decimal FundedAmount,
    decimal HeldAmount,
    decimal ReleasedAmount);

#endregion

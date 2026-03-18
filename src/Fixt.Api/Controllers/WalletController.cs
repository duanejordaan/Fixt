using System.Security.Claims;
using Fixt.Api.Filters;
using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Wallet and withdrawal management endpoints.
/// Tradie only.
/// </summary>
[Authorize(Policy = "RequireTradieRole")]
public class WalletController : ApiController
{
    private readonly IWalletService _walletService;
    private readonly ILogger<WalletController> _logger;

    public WalletController(IWalletService walletService, ILogger<WalletController> logger)
    {
        _walletService = walletService;
        _logger = logger;
    }

    /// <summary>
    /// Get current tradie's wallet.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(WalletDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetWallet(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _walletService.GetWalletAsync(userId.Value, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get wallet summary (balance overview).
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(WalletSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetWalletSummary(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _walletService.GetWalletAsync(userId.Value, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        var wallet = result.Value!;
        return Ok(new WalletSummaryDto(wallet.Id, wallet.AvailableBalance, wallet.PendingBalance, wallet.IsFrozen));
    }

    /// <summary>
    /// Get wallet transaction history.
    /// </summary>
    [HttpGet("transactions")]
    [ProducesResponseType(typeof(PagedResult<WalletTransactionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _walletService.GetTransactionsAsync(userId.Value, page, pageSize, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Request withdrawal from wallet.
    /// </summary>
    [HttpPost("withdraw")]
    [ProducesResponseType(typeof(PayoutDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestWithdrawal(
        [FromBody] WithdrawalRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Withdrawal requested by user {UserId}, amount: {Amount}, method: {Method}, idempotency key: {IdempotencyKey}",
            userId, request.Amount, request.Method, request.IdempotencyKey);

        var result = await _walletService.RequestWithdrawalAsync(userId.Value, request, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get withdrawal history.
    /// </summary>
    [HttpGet("withdrawals")]
    [ProducesResponseType(typeof(IReadOnlyList<PayoutSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetWithdrawals(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _walletService.GetWithdrawalsAsync(userId.Value, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get withdrawal/payout details.
    /// </summary>
    [HttpGet("withdrawals/{payoutId:guid}")]
    [ProducesResponseType(typeof(PayoutDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayout(Guid payoutId, CancellationToken cancellationToken)
    {
        var result = await _walletService.GetPayoutByIdAsync(payoutId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Cancel a pending withdrawal.
    /// </summary>
    [HttpPost("withdrawals/{payoutId:guid}/cancel")]
    [ProducesResponseType(typeof(PayoutDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelWithdrawal(Guid payoutId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        _logger.LogInformation(
            "Withdrawal cancellation requested by user {UserId} for payout {PayoutId}",
            userId, payoutId);

        var result = await _walletService.CancelWithdrawalAsync(userId.Value, payoutId, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Webhook: Payment provider callback for payout completion.
    /// Secured via HMAC-SHA256 signature verification.
    /// </summary>
    [HttpPost("/api/webhooks/payout/completed")]
    [AllowAnonymous]
    [VerifyWebhookSignature]
    [ProducesResponseType(typeof(PayoutDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PayoutCompleted(
        [FromBody] PayoutWebhookRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Payout completion webhook received for payout {PayoutId}, external ref: {ExternalReference}",
            request.PayoutId, request.ExternalReference);

        var result = await _walletService.CompletePayoutAsync(
            request.PayoutId,
            request.ExternalReference,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Webhook: Payment provider callback for payout failure.
    /// Secured via HMAC-SHA256 signature verification.
    /// </summary>
    [HttpPost("/api/webhooks/payout/failed")]
    [AllowAnonymous]
    [VerifyWebhookSignature]
    [ProducesResponseType(typeof(PayoutDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PayoutFailed(
        [FromBody] PayoutFailedWebhookRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Payout failure webhook received for payout {PayoutId}, reason: {Reason}",
            request.PayoutId, request.FailureReason);

        var result = await _walletService.FailPayoutAsync(
            request.PayoutId,
            request.FailureReason,
            cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

#region Webhook Request DTOs

public record PayoutWebhookRequest(
    Guid PayoutId,
    string ExternalReference);

public record PayoutFailedWebhookRequest(
    Guid PayoutId,
    string FailureReason);

#endregion

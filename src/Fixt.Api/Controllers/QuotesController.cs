using System.Security.Claims;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Quote management endpoints.
/// </summary>
public class QuotesController : ApiController
{
    private readonly IQuoteService _quoteService;
    private readonly ILogger<QuotesController> _logger;

    public QuotesController(IQuoteService quoteService, ILogger<QuotesController> logger)
    {
        _quoteService = quoteService;
        _logger = logger;
    }

    /// <summary>
    /// Submit a quote for a job. Tradie only.
    /// </summary>
    [HttpPost("/api/jobs/{jobId:guid}/quotes")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitQuote(
        Guid jobId,
        [FromBody] CreateQuoteRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.SubmitQuoteAsync(userId.Value, jobId, request, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get quotes for a job.
    /// Client sees all; Tradie sees own.
    /// </summary>
    [HttpGet("/api/jobs/{jobId:guid}/quotes")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<QuoteSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuotesForJob(Guid jobId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.GetQuotesForJobAsync(userId.Value, jobId, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Get quote details by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuote(Guid id, CancellationToken cancellationToken)
    {
        var result = await _quoteService.GetQuoteByIdAsync(id, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Update a quote (pending only). Tradie only.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateQuote(
        Guid id,
        [FromBody] UpdateQuoteRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.UpdateQuoteAsync(userId.Value, id, request, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Withdraw a quote. Tradie only.
    /// </summary>
    [HttpPost("{id:guid}/withdraw")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> WithdrawQuote(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.WithdrawQuoteAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Accept a quote. Client only.
    /// </summary>
    [HttpPost("{id:guid}/accept")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptQuote(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.AcceptQuoteAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Reject a quote. Client only.
    /// </summary>
    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = "RequireClientRole")]
    [ProducesResponseType(typeof(QuoteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectQuote(
        Guid id,
        [FromBody] RejectQuoteRequest? request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.RejectQuoteAsync(userId.Value, id, request?.Reason, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get current tradie's submitted quotes.
    /// </summary>
    [HttpGet("my")]
    [Authorize(Policy = "RequireTradieRole")]
    [ProducesResponseType(typeof(IReadOnlyList<QuoteSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMyQuotes(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _quoteService.GetTradieQuotesAsync(userId.Value, cancellationToken);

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

public record RejectQuoteRequest(string? Reason);

using System.Security.Claims;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Conversation and messaging endpoints.
/// </summary>
[Authorize]
public class ConversationsController : ApiController
{
    private readonly IMessageService _messageService;
    private readonly ILogger<ConversationsController> _logger;

    public ConversationsController(
        IMessageService messageService,
        ILogger<ConversationsController> logger)
    {
        _messageService = messageService;
        _logger = logger;
    }

    /// <summary>
    /// Get user's conversations.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ConversationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConversations(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _messageService.GetUserConversationsAsync(userId.Value, cancellationToken);
        return Ok(result.Value);
    }

    /// <summary>
    /// Get conversation with messages.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConversation(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _messageService.GetConversationAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(result.Value);
    }

    /// <summary>
    /// Send a message in a conversation.
    /// </summary>
    [HttpPost("{id:guid}/messages")]
    [ProducesResponseType(typeof(MessageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendMessage(
        Guid id,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _messageService.SendMessageAsync(userId.Value, id, request.Content, cancellationToken);

        if (result.IsFailure)
        {
            return result.Error!.Contains("not found")
                ? NotFound(new ErrorResponse(result.Error!))
                : BadRequest(new ErrorResponse(result.Error!));
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Mark messages in a conversation as read.
    /// </summary>
    [HttpPost("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _messageService.MarkConversationAsReadAsync(userId.Value, id, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error!));

        return Ok(new { message = "Messages marked as read." });
    }

    /// <summary>
    /// Start a conversation about a job.
    /// </summary>
    [HttpPost("/api/jobs/{jobId:guid}/conversations")]
    [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> StartConversation(
        Guid jobId,
        [FromBody] StartConversationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized(new ErrorResponse("User not found."));

        var result = await _messageService.StartConversationAsync(
            userId.Value, jobId, request.InitialMessage, cancellationToken);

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

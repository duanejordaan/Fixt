using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing conversations and messages.
/// </summary>
public interface IMessageService
{
    /// <summary>
    /// Get user's conversations.
    /// </summary>
    Task<Result<IReadOnlyList<ConversationSummaryDto>>> GetUserConversationsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get conversation with messages.
    /// </summary>
    Task<Result<ConversationDto>> GetConversationAsync(
        Guid userId,
        Guid conversationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Send a message in a conversation.
    /// </summary>
    Task<Result<MessageDto>> SendMessageAsync(
        Guid userId,
        Guid conversationId,
        string content,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Mark messages in a conversation as read.
    /// </summary>
    Task<Result> MarkConversationAsReadAsync(
        Guid userId,
        Guid conversationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Start a conversation about a job.
    /// Either user can initiate.
    /// </summary>
    Task<Result<ConversationDto>> StartConversationAsync(
        Guid userId,
        Guid jobId,
        string initialMessage,
        CancellationToken cancellationToken = default);
}

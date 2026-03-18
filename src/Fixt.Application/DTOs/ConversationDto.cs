namespace Fixt.Application.DTOs;

public record ConversationDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid ClientUserId,
    string ClientName,
    Guid TradieUserId,
    string TradieName,
    DateTime? LastMessageAt,
    int UnreadCount,
    MessageDto? LastMessage,
    DateTime CreatedAt);

public record ConversationSummaryDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    string OtherPartyName,
    DateTime? LastMessageAt,
    int UnreadCount,
    string? LastMessagePreview);

public record MessageDto(
    Guid Id,
    Guid ConversationId,
    Guid SenderUserId,
    string SenderName,
    string Content,
    bool IsRead,
    DateTime? ReadAt,
    DateTime CreatedAt);

public record SendMessageRequest(
    string Content);

public record StartConversationRequest(
    string InitialMessage);

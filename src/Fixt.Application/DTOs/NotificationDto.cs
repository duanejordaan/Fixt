using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs;

public record NotificationDto(
    Guid Id,
    NotificationType Type,
    string Title,
    string Message,
    Guid? ReferenceId,
    string? ReferenceType,
    bool IsRead,
    DateTime? ReadAt,
    DateTime CreatedAt);

public record NotificationSummaryDto(
    int UnreadCount,
    int TotalCount);

using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing user notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Get paginated notifications for a user.
    /// </summary>
    Task<Result<PagedResult<NotificationDto>>> GetUserNotificationsAsync(
        Guid userId,
        bool? isRead,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get unread notification count for a user.
    /// </summary>
    Task<Result<NotificationSummaryDto>> GetNotificationSummaryAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Mark a single notification as read.
    /// </summary>
    Task<Result> MarkAsReadAsync(
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Mark all notifications as read for a user.
    /// </summary>
    Task<Result> MarkAllAsReadAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a notification for a user.
    /// </summary>
    Task<Result<NotificationDto>> CreateNotificationAsync(
        Guid userId,
        NotificationType type,
        string title,
        string message,
        Guid? referenceId = null,
        string? referenceType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Notify all matching tradies about a new job.
    /// </summary>
    Task NotifyMatchingTradiesAsync(
        Job job,
        CancellationToken cancellationToken = default);
}

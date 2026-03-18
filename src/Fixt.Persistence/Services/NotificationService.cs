using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence;

namespace Fixt.Persistence.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly ITradieProfileRepository _tradieProfileRepository;
    private readonly FixtDbContext _dbContext;

    public NotificationService(
        INotificationRepository notificationRepository,
        ITradieProfileRepository tradieProfileRepository,
        FixtDbContext dbContext)
    {
        _notificationRepository = notificationRepository;
        _tradieProfileRepository = tradieProfileRepository;
        _dbContext = dbContext;
    }

    public async Task<Result<PagedResult<NotificationDto>>> GetUserNotificationsAsync(
        Guid userId,
        bool? isRead,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _notificationRepository.GetByUserIdAsync(userId, isRead, page, pageSize, cancellationToken);

        var dtos = result.Items.Select(MapToDto).ToList();

        return Result.Success(new PagedResult<NotificationDto>(
            dtos,
            result.TotalCount,
            result.Page,
            result.PageSize));
    }

    public async Task<Result<NotificationSummaryDto>> GetNotificationSummaryAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var unreadCount = await _notificationRepository.GetUnreadCountAsync(userId, cancellationToken);
        var totalCount = await _notificationRepository.CountAsync(n => n.UserId == userId, cancellationToken);

        return Result.Success(new NotificationSummaryDto(unreadCount, totalCount));
    }

    public async Task<Result> MarkAsReadAsync(
        Guid userId,
        Guid notificationId,
        CancellationToken cancellationToken = default)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
        
        if (notification == null)
            return Result.Failure("Notification not found.");

        if (notification.UserId != userId)
            return Result.Failure("You can only mark your own notifications as read.");

        await _notificationRepository.MarkAsReadAsync(notificationId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> MarkAllAsReadAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _notificationRepository.MarkAllAsReadAsync(userId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<NotificationDto>> CreateNotificationAsync(
        Guid userId,
        NotificationType type,
        string title,
        string message,
        Guid? referenceId = null,
        string? referenceType = null,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Message = message,
            ReferenceId = referenceId,
            ReferenceType = referenceType,
            IsRead = false
        };

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(notification));
    }

    public async Task NotifyMatchingTradiesAsync(
        Job job,
        CancellationToken cancellationToken = default)
    {
        // Find tradies who match job criteria:
        // - Their PrimaryTrade or AdditionalTrades contains the job category
        // - Their ServiceAreas contains the job city
        // - They are verified
        var matchingTradies = await _tradieProfileRepository.FindMatchingTradiesAsync(
            job.Category,
            job.City,
            cancellationToken);

        // Create notifications for each matching tradie
        var notifications = matchingTradies.Select(tradie => new Notification
        {
            UserId = tradie.UserId,
            Type = NotificationType.NewJob,
            Title = "New Job Opportunity",
            Message = $"A new {job.Category} job has been posted in {job.City}: {job.Title}",
            ReferenceId = job.Id,
            ReferenceType = "Job",
            IsRead = false
        });

        await _notificationRepository.AddRangeAsync(notifications, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Future: Send push notifications / emails here
    }

    private static NotificationDto MapToDto(Notification notification) => new(
        notification.Id,
        notification.Type,
        notification.Title,
        notification.Message,
        notification.ReferenceId,
        notification.ReferenceType,
        notification.IsRead,
        notification.ReadAt,
        notification.CreatedAt);
}

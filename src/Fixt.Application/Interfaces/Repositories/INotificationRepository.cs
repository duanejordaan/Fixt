using Fixt.Application.Common;
using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface INotificationRepository : IRepository<Notification>
{
    Task<PagedResult<Notification>> GetByUserIdAsync(
        Guid userId,
        bool? isRead,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}

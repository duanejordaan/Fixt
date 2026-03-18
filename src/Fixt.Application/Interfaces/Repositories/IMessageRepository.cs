using Fixt.Application.Common;
using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IMessageRepository : IRepository<Message>
{
    Task<PagedResult<Message>> GetByConversationIdAsync(
        Guid conversationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(
        Guid conversationId,
        Guid recipientUserId,
        CancellationToken cancellationToken = default);

    Task<Message?> GetLatestByConversationIdAsync(
        Guid conversationId,
        CancellationToken cancellationToken = default);
}

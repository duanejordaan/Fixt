using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IConversationRepository : IRepository<Conversation>
{
    Task<Conversation?> GetWithMessagesAsync(
        Guid id,
        int messageLimit = 50,
        CancellationToken cancellationToken = default);

    Task<Conversation?> GetByParticipantsAsync(
        Guid jobId,
        Guid clientUserId,
        Guid tradieUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Conversation>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountForUserAsync(
        Guid conversationId,
        Guid userId,
        CancellationToken cancellationToken = default);
}

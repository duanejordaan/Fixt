using Fixt.Application.Common;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class MessageRepository : Repository<Message>, IMessageRepository
{
    public MessageRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Message>> GetByConversationIdAsync(
        Guid conversationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(m => m.SenderUser)
            .Where(m => m.ConversationId == conversationId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .OrderBy(m => m.CreatedAt) // Reverse for chronological order
            .ToListAsync(cancellationToken);

        return new PagedResult<Message>(items, totalCount, page, pageSize);
    }

    public async Task MarkAsReadAsync(
        Guid conversationId,
        Guid recipientUserId,
        CancellationToken cancellationToken = default)
    {
        var unreadMessages = await DbSet
            .Where(m => 
                m.ConversationId == conversationId && 
                m.SenderUserId != recipientUserId && 
                !m.IsRead)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;
        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
            message.ReadAt = now;
        }
    }

    public async Task<Message?> GetLatestByConversationIdAsync(
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(m => m.SenderUser)
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

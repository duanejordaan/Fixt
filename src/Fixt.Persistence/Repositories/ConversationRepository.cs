using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class ConversationRepository : Repository<Conversation>, IConversationRepository
{
    public ConversationRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Conversation?> GetWithMessagesAsync(
        Guid id,
        int messageLimit = 50,
        CancellationToken cancellationToken = default)
    {
        var conversation = await DbSet
            .Include(c => c.Job)
            .Include(c => c.ClientUser)
            .Include(c => c.TradieUser)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (conversation == null)
            return null;

        // Load latest messages separately for better performance
        var messages = await Context.Set<Message>()
            .Where(m => m.ConversationId == id)
            .OrderByDescending(m => m.CreatedAt)
            .Take(messageLimit)
            .Include(m => m.SenderUser)
            .ToListAsync(cancellationToken);

        // Reverse to get chronological order
        conversation.Messages = messages.OrderBy(m => m.CreatedAt).ToList();

        return conversation;
    }

    public async Task<Conversation?> GetByParticipantsAsync(
        Guid jobId,
        Guid clientUserId,
        Guid tradieUserId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Job)
            .Include(c => c.ClientUser)
            .Include(c => c.TradieUser)
            .FirstOrDefaultAsync(c => 
                c.JobId == jobId && 
                c.ClientUserId == clientUserId && 
                c.TradieUserId == tradieUserId, 
                cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(c => c.Job)
            .Include(c => c.ClientUser)
            .Include(c => c.TradieUser)
            .Where(c => c.ClientUserId == userId || c.TradieUserId == userId)
            .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountForUserAsync(
        Guid conversationId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Message>()
            .CountAsync(m => 
                m.ConversationId == conversationId && 
                m.SenderUserId != userId && 
                !m.IsRead, 
                cancellationToken);
    }
}

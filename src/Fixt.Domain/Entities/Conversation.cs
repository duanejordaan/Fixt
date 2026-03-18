using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// A conversation between a client and tradie about a job.
/// </summary>
public class Conversation : AuditableEntity
{
    /// <summary>
    /// The job this conversation is about.
    /// </summary>
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;

    /// <summary>
    /// The client user in the conversation.
    /// </summary>
    public Guid ClientUserId { get; set; }
    public User ClientUser { get; set; } = null!;

    /// <summary>
    /// The tradie user in the conversation.
    /// </summary>
    public Guid TradieUserId { get; set; }
    public User TradieUser { get; set; } = null!;

    /// <summary>
    /// When the last message was sent.
    /// </summary>
    public DateTime? LastMessageAt { get; set; }

    /// <summary>
    /// Messages in this conversation.
    /// </summary>
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}

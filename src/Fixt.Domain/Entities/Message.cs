using Fixt.Domain.Common;

namespace Fixt.Domain.Entities;

/// <summary>
/// A message within a conversation.
/// </summary>
public class Message : AuditableEntity
{
    /// <summary>
    /// The conversation this message belongs to.
    /// </summary>
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;

    /// <summary>
    /// The user who sent this message.
    /// </summary>
    public Guid SenderUserId { get; set; }
    public User SenderUser { get; set; } = null!;

    /// <summary>
    /// Message content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Whether the message has been read by the recipient.
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// When the message was read.
    /// </summary>
    public DateTime? ReadAt { get; set; }
}

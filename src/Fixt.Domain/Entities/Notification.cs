using Fixt.Domain.Common;
using Fixt.Domain.Enums;

namespace Fixt.Domain.Entities;

/// <summary>
/// Notification entity for alerting users about platform events.
/// </summary>
public class Notification : AuditableEntity
{
    /// <summary>
    /// User who receives this notification.
    /// </summary>
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>
    /// Type of notification.
    /// </summary>
    public NotificationType Type { get; set; }

    /// <summary>
    /// Notification title for display.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Notification message content.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Reference ID to related entity (Job, Quote, etc.).
    /// </summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>
    /// Type of the referenced entity ("Job", "Quote", "Conversation", etc.).
    /// </summary>
    public string? ReferenceType { get; set; }

    /// <summary>
    /// Whether the notification has been read.
    /// </summary>
    public bool IsRead { get; set; }

    /// <summary>
    /// When the notification was read.
    /// </summary>
    public DateTime? ReadAt { get; set; }
}

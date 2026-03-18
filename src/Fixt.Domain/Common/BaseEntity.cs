namespace Fixt.Domain.Common;

/// <summary>
/// Base entity with common identifier.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

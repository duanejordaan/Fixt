namespace Fixt.Domain.Common;

/// <summary>
/// Base entity with audit fields for tracking creation and modification.
/// All domain entities requiring audit trails should inherit from this.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public Guid? ModifiedBy { get; set; }
}

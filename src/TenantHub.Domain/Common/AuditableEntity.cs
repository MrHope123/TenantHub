namespace TenantHub.Domain.Common;

/// <summary>
/// Extends BaseEntity with audit timestamps and actor tracking.
/// Values are auto-stamped by AuditableEntitySaveChangesInterceptor
/// in the Infrastructure layer — no handler needs to set them manually.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public string? ModifiedBy { get; set; }
}

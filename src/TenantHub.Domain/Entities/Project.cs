using TenantHub.Domain.Common;
using TenantHub.Domain.Enums;

namespace TenantHub.Domain.Entities;

/// <summary>
/// A project owned by a tenant.
/// All queries are automatically scoped to the current tenant via
/// the global query filter on TenantId — handlers never filter manually.
/// </summary>
public class Project : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ProjectStatus Status { get; private set; } = ProjectStatus.Planning;
    public DateTime? Deadline { get; private set; }

    // Navigation
    public Tenant Tenant { get; private set; } = null!;
    public ICollection<ProjectTask> Tasks { get; private set; } = new List<ProjectTask>();

    private Project() { }

    public static Project Create(
        Guid tenantId,
        string name,
        string description,
        DateTime? deadline = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Project
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name.Trim(),
            Description = description.Trim(),
            Status = ProjectStatus.Planning,
            Deadline = deadline
        };
    }

    public void UpdateDetails(string name, string description, DateTime? deadline)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Description = description.Trim();
        Deadline = deadline;
    }

    public void ChangeStatus(ProjectStatus status) => Status = status;

    public void Complete()
    {
        if (Status == ProjectStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled project.");

        Status = ProjectStatus.Completed;
    }
}

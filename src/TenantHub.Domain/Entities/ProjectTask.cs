using TenantHub.Domain.Common;
using TenantHub.Domain.Events;
using DomainTaskStatus = TenantHub.Domain.Enums.TaskStatus;

namespace TenantHub.Domain.Entities;

/// <summary>
/// A task within a project, assigned to a user.
/// Raising TaskCompletedEvent on Complete() lets the Application layer
/// react to the state change without coupling the domain to handlers.
/// </summary>
public class ProjectTask : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid ProjectId { get; private set; }
    public Guid? AssignedToUserId { get; private set; }

    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DomainTaskStatus Status { get; private set; } = DomainTaskStatus.Todo;
    public DateTime? DueDate { get; private set; }

    // Navigation
    public Project Project { get; private set; } = null!;
    public User? AssignedTo { get; private set; }

    private ProjectTask() { }

    public static ProjectTask Create(
        Guid tenantId,
        Guid projectId,
        string title,
        string description = "",
        DateTime? dueDate = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return new ProjectTask
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ProjectId = projectId,
            Title = title.Trim(),
            Description = description.Trim(),
            Status = DomainTaskStatus.Todo,
            DueDate = dueDate
        };
    }

    public void UpdateDetails(string title, string description, DateTime? dueDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title.Trim();
        Description = description.Trim();
        DueDate = dueDate;
    }

    public void AssignTo(Guid userId) => AssignedToUserId = userId;

    public void Unassign() => AssignedToUserId = null;

    public void Start()
    {
        if (Status != DomainTaskStatus.Todo)
            throw new InvalidOperationException("Only a Todo task can be started.");

        Status = DomainTaskStatus.InProgress;
    }

    public void Complete()
    {
        if (Status == DomainTaskStatus.Done)
            throw new InvalidOperationException("Task is already completed.");

        if (Status == DomainTaskStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled task.");

        Status = DomainTaskStatus.Done;

        // Raise a domain event — the Application layer handles side effects
        AddDomainEvent(new TaskCompletedEvent(Id, TenantId, ProjectId));
    }

    public void Cancel()
    {
        if (Status == DomainTaskStatus.Done)
            throw new InvalidOperationException("Cannot cancel a completed task.");

        Status = DomainTaskStatus.Cancelled;
    }
}

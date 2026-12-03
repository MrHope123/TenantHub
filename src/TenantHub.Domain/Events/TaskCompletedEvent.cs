using TenantHub.Domain.Common;

namespace TenantHub.Domain.Events;

/// <summary>
/// Raised when a ProjectTask is marked as Done.
/// Handlers in the Application layer can react to this —
/// e.g. sending a notification, updating project progress stats.
/// </summary>
public sealed class TaskCompletedEvent : BaseEvent
{
    public Guid TaskId { get; }
    public Guid TenantId { get; }
    public Guid ProjectId { get; }

    public TaskCompletedEvent(Guid taskId, Guid tenantId, Guid projectId)
    {
        TaskId = taskId;
        TenantId = tenantId;
        ProjectId = projectId;
    }
}

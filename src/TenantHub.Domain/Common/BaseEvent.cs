namespace TenantHub.Domain.Common;

/// <summary>
/// Marker base class for all domain events.
/// Concrete events (e.g. TaskCompletedEvent) inherit from this.
/// The Infrastructure layer dispatches these via MediatR after SaveChanges.
/// </summary>
public abstract class BaseEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

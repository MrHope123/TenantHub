using FluentAssertions;
using TenantHub.Domain.Entities;
using TenantHub.Domain.Events;
using TenantHub.Domain.Enums;
using DomainTaskStatus = TenantHub.Domain.Enums.TaskStatus;

namespace TenantHub.Domain.UnitTests.Entities;

public class ProjectTaskTests
{
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Guid _projectId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidArguments_ShouldReturnTask()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");

        task.Should().NotBeNull();
        task.Id.Should().NotBeEmpty();
        task.Title.Should().Be("Implement login");
        task.Status.Should().Be(DomainTaskStatus.Todo);
        task.TenantId.Should().Be(_tenantId);
        task.ProjectId.Should().Be(_projectId);
    }

    [Fact]
    public void Complete_ShouldSetStatusToDoneAndRaiseDomainEvent()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");

        task.Complete();

        task.Status.Should().Be(DomainTaskStatus.Done);
        task.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<TaskCompletedEvent>();
    }

    [Fact]
    public void Complete_AlreadyDone_ShouldThrow()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");
        task.Complete();

        var act = () => task.Complete();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*already completed*");
    }

    [Fact]
    public void Complete_CancelledTask_ShouldThrow()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");
        task.Cancel();

        var act = () => task.Complete();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*cancelled*");
    }

    [Fact]
    public void Start_FromTodo_ShouldSetStatusToInProgress()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");

        task.Start();

        task.Status.Should().Be(DomainTaskStatus.InProgress);
    }

    [Fact]
    public void Start_NotFromTodo_ShouldThrow()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");
        task.Start();

        var act = () => task.Start();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Todo*");
    }

    [Fact]
    public void AssignTo_ShouldSetAssignedToUserId()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");
        var userId = Guid.NewGuid();

        task.AssignTo(userId);

        task.AssignedToUserId.Should().Be(userId);
    }

    [Fact]
    public void Unassign_ShouldClearAssignedToUserId()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");
        task.AssignTo(Guid.NewGuid());

        task.Unassign();

        task.AssignedToUserId.Should().BeNull();
    }

    [Fact]
    public void TaskCompletedEvent_ShouldCarryCorrectIds()
    {
        var task = ProjectTask.Create(_tenantId, _projectId, "Implement login");

        task.Complete();

        var evt = task.DomainEvents.OfType<TaskCompletedEvent>().Single();
        evt.TaskId.Should().Be(task.Id);
        evt.TenantId.Should().Be(_tenantId);
        evt.ProjectId.Should().Be(_projectId);
    }
}

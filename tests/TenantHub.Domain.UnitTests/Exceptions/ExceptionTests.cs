using FluentAssertions;
using TenantHub.Domain.Exceptions;

namespace TenantHub.Domain.UnitTests.Exceptions;

public class ExceptionTests
{
    [Fact]
    public void NotFoundException_ShouldIncludeEntityNameAndKey()
    {
        var ex = new NotFoundException("Tenant", Guid.Parse("11111111-1111-1111-1111-111111111111"));

        ex.Message.Should().Contain("Tenant");
        ex.Message.Should().Contain("11111111-1111-1111-1111-111111111111");
    }

    [Fact]
    public void ForbiddenAccessException_DefaultMessage_ShouldNotBeEmpty()
    {
        var ex = new ForbiddenAccessException();

        ex.Message.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void ForbiddenAccessException_CustomMessage_ShouldReturnIt()
    {
        var ex = new ForbiddenAccessException("Cross-tenant access denied.");

        ex.Message.Should().Be("Cross-tenant access denied.");
    }

    [Fact]
    public void DomainException_ShouldCarryMessage()
    {
        var ex = new DomainException("Cannot complete a cancelled task.");

        ex.Message.Should().Be("Cannot complete a cancelled task.");
    }
}

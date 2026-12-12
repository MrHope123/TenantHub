using FluentAssertions;
using TenantHub.Domain.Entities;
using TenantHub.Domain.Enums;

namespace TenantHub.Domain.UnitTests.Entities;

public class TenantTests
{
    [Fact]
    public void Create_WithValidArguments_ShouldReturnTenant()
    {
        // Arrange & Act
        var tenant = Tenant.Create("Acme Corp", "acme-corp", TenantPlan.Starter);

        // Assert
        tenant.Should().NotBeNull();
        tenant.Id.Should().NotBeEmpty();
        tenant.Name.Should().Be("Acme Corp");
        tenant.Slug.Should().Be("acme-corp");
        tenant.Plan.Should().Be(TenantPlan.Starter);
        tenant.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_SlugShouldBeLowercased()
    {
        var tenant = Tenant.Create("Acme Corp", "ACME-CORP");

        tenant.Slug.Should().Be("acme-corp");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ShouldThrow(string name)
    {
        var act = () => Tenant.Create(name, "acme");

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptySlug_ShouldThrow(string slug)
    {
        var act = () => Tenant.Create("Acme", slug);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        var tenant = Tenant.Create("Acme Corp", "acme");

        tenant.Deactivate();

        tenant.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_AfterDeactivation_ShouldSetIsActiveToTrue()
    {
        var tenant = Tenant.Create("Acme Corp", "acme");
        tenant.Deactivate();

        tenant.Activate();

        tenant.IsActive.Should().BeTrue();
    }

    [Fact]
    public void UpdateDetails_ShouldChangeName()
    {
        var tenant = Tenant.Create("Acme Corp", "acme");

        tenant.UpdateDetails("Acme Corporation", TenantPlan.Professional);

        tenant.Name.Should().Be("Acme Corporation");
        tenant.Plan.Should().Be(TenantPlan.Professional);
    }
}

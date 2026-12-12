using TenantHub.Domain.Common;
using TenantHub.Domain.Enums;

namespace TenantHub.Domain.Entities;

/// <summary>
/// Represents a company (tenant) registered on the platform.
/// The Slug is used in subdomain routing: acme.tenanthub.com
/// Every other entity that is tenant-scoped stores a TenantId FK back here.
/// </summary>
public class Tenant : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// URL-safe unique identifier used in subdomain routing.
    /// Rules: lowercase, alphanumeric + hyphens only, max 63 chars.
    /// Example: "acme-corp"
    /// </summary>
    public string Slug { get; private set; } = string.Empty;

    public TenantPlan Plan { get; private set; } = TenantPlan.Free;

    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<User> Users { get; private set; } = new List<User>();
    public ICollection<Project> Projects { get; private set; } = new List<Project>();

    // EF Core requires a parameterless constructor
    private Tenant() { }

    public static Tenant Create(string name, string slug, TenantPlan plan = TenantPlan.Free)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        return new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Slug = slug.ToLowerInvariant().Trim(),
            Plan = plan,
            IsActive = true
        };
    }

    public void UpdateDetails(string name, TenantPlan plan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Plan = plan;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

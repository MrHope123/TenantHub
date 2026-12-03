using TenantHub.Domain.Common;
using TenantHub.Domain.Enums;

namespace TenantHub.Domain.Entities;

/// <summary>
/// A user belonging to a tenant.
/// B2CObjectId links this record to the Azure AD B2C identity.
/// The global query filter on TenantId ensures users from one tenant
/// are never visible to another tenant.
/// </summary>
public class User : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }

    /// <summary>Azure AD B2C object ID — the external identity reference.</summary>
    public string B2CObjectId { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; } = UserRole.Employee;
    public bool IsActive { get; private set; } = true;

    // Navigation
    public Tenant Tenant { get; private set; } = null!;
    public ICollection<ProjectTask> AssignedTasks { get; private set; } = new List<ProjectTask>();

    private User() { }

    public static User Create(
        Guid tenantId,
        string b2cObjectId,
        string email,
        string fullName,
        UserRole role = UserRole.Employee)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(b2cObjectId);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);

        return new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            B2CObjectId = b2cObjectId,
            Email = email.ToLowerInvariant().Trim(),
            FullName = fullName.Trim(),
            Role = role,
            IsActive = true
        };
    }

    public void UpdateProfile(string fullName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        FullName = fullName.Trim();
    }

    public void ChangeRole(UserRole role) => Role = role;
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

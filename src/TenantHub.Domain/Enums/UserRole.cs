namespace TenantHub.Domain.Enums;

public enum UserRole
{
    SuperAdmin = 0,   // Platform-level: can see all tenants (cross-tenant admin)
    TenantAdmin = 1,  // Tenant-level: manages users and projects within one tenant
    Employee = 2      // Regular user: creates and works on tasks within a tenant
}

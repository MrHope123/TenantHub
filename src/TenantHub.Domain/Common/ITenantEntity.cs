namespace TenantHub.Domain.Common;

/// <summary>
/// Marks an entity as tenant-scoped.
///
/// Every entity implementing this interface gets an EF Core HasQueryFilter
/// applied automatically in ApplicationDbContext — meaning every LINQ query
/// is silently scoped to the current tenant's TenantId.
///
/// To intentionally query across tenants (e.g. admin lookup), use
/// dbContext.Set&lt;T&gt;().IgnoreQueryFilters().
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; set; }
}

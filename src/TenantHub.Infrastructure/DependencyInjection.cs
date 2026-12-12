using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TenantHub.Infrastructure;

/// <summary>
/// Registers all Infrastructure layer services.
/// Called from TenantHub.API Program.cs: builder.Services.AddInfrastructure(config)
/// Full implementation (EF Core, TenantContext, interceptors) added in Task 3.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core DbContext, TenantContext, interceptors registered here in Task 3
        return services;
    }
}

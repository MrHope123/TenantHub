using Microsoft.Extensions.DependencyInjection;

namespace TenantHub.Application;

/// <summary>
/// Registers all Application layer services.
/// Called from TenantHub.API Program.cs: builder.Services.AddApplication()
/// Full implementation added in Task 2.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR, FluentValidation, AutoMapper registered here in Task 2
        return services;
    }
}

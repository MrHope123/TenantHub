namespace TenantHub.Domain.Exceptions;

/// <summary>
/// Thrown when a requested entity does not exist.
/// The ExceptionHandlingMiddleware maps this to HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"Entity \"{name}\" with key ({key}) was not found.") { }
}

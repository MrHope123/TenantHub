namespace TenantHub.Domain.Exceptions;

/// <summary>
/// Thrown when an authenticated user attempts an action they are not
/// authorized to perform (e.g. accessing another tenant's data).
/// The ExceptionHandlingMiddleware maps this to HTTP 403.
/// </summary>
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException()
        : base("You do not have permission to perform this action.") { }

    public ForbiddenAccessException(string message)
        : base(message) { }
}

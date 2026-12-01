namespace TenantHub.Domain.Exceptions;

/// <summary>
/// Base class for domain rule violations.
/// Use this for business rule errors that are not 404 or 403 —
/// e.g. "Cannot complete a cancelled task."
/// The ExceptionHandlingMiddleware maps this to HTTP 422 Unprocessable Entity.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message) { }
}

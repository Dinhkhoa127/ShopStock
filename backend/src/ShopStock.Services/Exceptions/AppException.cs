namespace ShopStock.Services.Exceptions;

/// <summary>
/// An expected business error. The API turns it into an RFC 9457 problem response (NFR-USE-04):
/// <see cref="Code"/> is stable for programs, <see cref="Exception.Message"/> is Vietnamese for people.
/// </summary>
public abstract class AppException(string code, string message) : Exception(message)
{
    /// <summary>Stable error code, e.g. <c>warehouse.code_taken</c>.</summary>
    public string Code { get; } = code;
}

/// <summary>Nobody is signed in: wrong password, or the session ended. HTTP 401.</summary>
public sealed class UnauthenticatedException(string code, string message) : AppException(code, message);

/// <summary>We know who it is, and the answer is still no. HTTP 403.</summary>
public sealed class ForbiddenException(string code, string message) : AppException(code, message);

/// <summary>The thing asked for does not exist. HTTP 404.</summary>
public sealed class NotFoundException(string code, string message) : AppException(code, message);

/// <summary>The request clashes with current data, e.g. a duplicate code or a wrong status. HTTP 409.</summary>
public sealed class ConflictException(string code, string message) : AppException(code, message);

/// <summary>A business rule says no, e.g. not enough stock. HTTP 422.</summary>
public sealed class BusinessRuleException(string code, string message) : AppException(code, message);

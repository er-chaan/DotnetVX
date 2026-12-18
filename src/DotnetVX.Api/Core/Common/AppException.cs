namespace DotnetVX.Api.Core.Common;

public abstract class AppException(string title, string message, int statusCode) : Exception(message)
{
    public string Title { get; } = title;
    public int StatusCode { get; } = statusCode;
}

public sealed class NotFoundException(string message)
    : AppException("Not Found", message, 404);

public sealed class UnauthorizedException(string message)
    : AppException("Unauthorized", message, 401);

public sealed class ForbiddenException(string message)
    : AppException("Forbidden", message, 403);

public sealed class ConflictException(string message)
    : AppException("Conflict", message, 409);

public sealed class DomainValidationException(
    string message,
    IReadOnlyDictionary<string, string[]> errors)
    : AppException("Validation Failed", message, 422)
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

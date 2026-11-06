namespace BookReviewer.API.Helpers;

/// <summary>Exceções de negócio. O ErrorHandlingMiddleware converte cada uma no status HTTP correspondente.</summary>
public class AppException(int statusCode, string message, Dictionary<string, string[]> errors = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public Dictionary<string, string[]> Errors { get; } = errors;
}

public class BadRequestException(string message, Dictionary<string, string[]> errors = null)
    : AppException(StatusCodes.Status400BadRequest, message, errors);

public class UnauthorizedException(string message) : AppException(StatusCodes.Status401Unauthorized, message);

public class ForbiddenException(string message) : AppException(StatusCodes.Status403Forbidden, message);

public class NotFoundException(string message) : AppException(StatusCodes.Status404NotFound, message);

public class ConflictException(string message) : AppException(StatusCodes.Status409Conflict, message);

using QuoteHub.Domain.Exceptions;

namespace QuoteHub.Api.Middlewares;

public static class ExceptionStatusCodes
{
    private static readonly Dictionary<Type, int> _statusCodeByException = new()
    {
        [typeof(ValidationException)] = StatusCodes.Status400BadRequest,
        [typeof(ForbiddenException)] = StatusCodes.Status403Forbidden,
        [typeof(NotFoundException)] = StatusCodes.Status404NotFound,
        [typeof(ConflictException)] = StatusCodes.Status409Conflict,
    };

    public static bool TryGet(Type exceptionType, out int statusCode) =>
        _statusCodeByException.TryGetValue(exceptionType, out statusCode);
}

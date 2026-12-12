using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Middlewares;

public sealed class ApiExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;
    private readonly ILogger<ApiExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception is QuoteHubException expected && ExceptionStatusCodes.TryGet(expected.GetType(), out var statusCode)
            ? ForExpected(expected, statusCode)
            : ForUnexpected(httpContext, exception);

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static ProblemDetails ForExpected(QuoteHubException exception, int statusCode)
    {
        var problem = exception is ValidationException validation
            ? new HttpValidationProblemDetails(validation.Errors)
            : new ProblemDetails();

        problem.Status = statusCode;
        problem.Title = exception.Message;
        problem.Extensions["code"] = exception.Code;

        return problem;
    }

    private ProblemDetails ForUnexpected(HttpContext httpContext, Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception processing {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = Message.UnexpectedError,
        };
    }
}

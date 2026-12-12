using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Filters;

public static class InvalidModelStateResponse
{
    private const string _bodyField = "body";

    public static IActionResult Create(ActionContext context)
    {
        var sanitized = new ModelStateDictionary();
        foreach (var (key, entry) in context.ModelState)
        {
            if (entry.Errors.Count > 0)
            {
                sanitized.AddModelError(ToField(key), Message.InvalidRequestValue);
            }
        }

        var problem = context.HttpContext.RequestServices
            .GetRequiredService<ProblemDetailsFactory>()
            .CreateValidationProblemDetails(context.HttpContext, sanitized, StatusCodes.Status400BadRequest, Message.ValidationFailed);
        problem.Extensions["code"] = ErrorCode.ValidationFailed;

        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    }

    // "$.admin.email" -> "admin.email"; the root ("$") or the action parameter itself -> "body".
    private static string ToField(string key) =>
        key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : _bodyField;
}

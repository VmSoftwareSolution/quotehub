using System.Security.Claims;

namespace QuoteHub.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public const string SubjectClaimType = "sub";

    public static string GetIdentityId(this ClaimsPrincipal user) =>
        user.FindFirstValue(SubjectClaimType)
            ?? throw new InvalidOperationException($"The authenticated principal has no '{SubjectClaimType}' claim.");
}

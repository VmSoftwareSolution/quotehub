using System.ComponentModel.DataAnnotations;

namespace QuoteHub.Infrastructure.Identity;

public sealed class KeycloakOptions : IValidatableObject
{
    public const string SectionName = "Keycloak";

    [Required]
    [Url]
    public string BaseUrl { get; init; } = string.Empty;

    [Required]
    public string Realm { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required]
    public string AdminClientId { get; init; } = string.Empty;

    [Required]
    public string AdminClientSecret { get; init; } = string.Empty;

    public bool RequireHttpsMetadata { get; init; } = true;

    public string Authority => $"{BaseUrl.TrimEnd('/')}/realms/{Realm}";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (RequireHttpsMetadata && !BaseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "Keycloak:BaseUrl must use https unless Keycloak:RequireHttpsMetadata is false.",
                [nameof(BaseUrl)]);
        }
    }
}

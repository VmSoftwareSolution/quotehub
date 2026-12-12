using System.ComponentModel.DataAnnotations;

namespace QuoteHub.Infrastructure.Security;

public sealed class EncryptionOptions : IValidatableObject
{
    public const string SectionName = "Encryption";

    private const int _keySizeInBytes = 32;

    [Required]
    public string ActiveKeyId { get; init; } = string.Empty;

    public Dictionary<string, string> Keys { get; init; } = [];

    [Required]
    public string LookupHashKey { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Keys.ContainsKey(ActiveKeyId))
        {
            yield return new ValidationResult(
                $"Encryption:Keys must contain the active key '{ActiveKeyId}'.",
                [nameof(Keys)]);
        }

        foreach (var (keyId, key) in Keys)
        {
            if (keyId.Contains(SensitiveDataProtector.KeyIdSeparator, StringComparison.Ordinal))
            {
                yield return new ValidationResult(
                    $"Encryption key id '{keyId}' must not contain '{SensitiveDataProtector.KeyIdSeparator}'.",
                    [nameof(Keys)]);
            }

            if (!IsBase64OfLength(key, _keySizeInBytes))
            {
                yield return new ValidationResult(
                    $"Encryption:Keys:{keyId} must be {_keySizeInBytes} random bytes encoded in base64.",
                    [nameof(Keys)]);
            }
        }

        if (!IsBase64OfLength(LookupHashKey, _keySizeInBytes))
        {
            yield return new ValidationResult(
                $"Encryption:LookupHashKey must be {_keySizeInBytes} random bytes encoded in base64.",
                [nameof(LookupHashKey)]);
        }
    }

    private static bool IsBase64OfLength(string value, int length)
    {
        var buffer = new byte[length + 1];
        return Convert.TryFromBase64String(value, buffer, out var written) && written == length;
    }
}

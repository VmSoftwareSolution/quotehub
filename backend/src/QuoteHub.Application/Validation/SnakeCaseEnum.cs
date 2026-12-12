using System.Text.Json;

namespace QuoteHub.Application.Validation;

public static class SnakeCaseEnum
{
    public static bool IsDefined<TEnum>(string? value) where TEnum : struct, Enum =>
        value is null || TryParse<TEnum>(value, out _);

    public static TEnum? ParseOrNull<TEnum>(string? value) where TEnum : struct, Enum =>
        value is not null && TryParse<TEnum>(value, out var parsed) ? parsed : null;

    private static bool TryParse<TEnum>(string value, out TEnum parsed) where TEnum : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<TEnum>())
        {
            if (string.Equals(JsonNamingPolicy.SnakeCaseLower.ConvertName(candidate.ToString()), value.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                parsed = candidate;
                return true;
            }
        }

        parsed = default;
        return false;
    }
}

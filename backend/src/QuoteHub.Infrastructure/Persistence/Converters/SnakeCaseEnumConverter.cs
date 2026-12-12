using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace QuoteHub.Infrastructure.Persistence.Converters;

internal sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(value => ToColumn(value), value => FromColumn(value))
    where TEnum : struct, Enum
{
    private static string ToColumn(TEnum value) => JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString());

    private static TEnum FromColumn(string value) => Enum.Parse<TEnum>(value.Replace("_", string.Empty, StringComparison.Ordinal), true);
}

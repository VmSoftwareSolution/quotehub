using System.Globalization;
using System.Text.Json;
using FluentValidation;

namespace QuoteHub.Application.Validation;

public static class ValidationConventions
{
    public static void Apply()
    {
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("es");
        ValidatorOptions.Global.PropertyNameResolver = (_, member, _) => member is null ? null : ToSnakeCase(member.Name);
        ValidatorOptions.Global.DisplayNameResolver = (_, member, _) => member is null ? null : ToSnakeCase(member.Name);
    }

    private static string ToSnakeCase(string name) => JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
}

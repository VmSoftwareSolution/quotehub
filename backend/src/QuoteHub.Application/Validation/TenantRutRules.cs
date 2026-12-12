using FluentValidation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Validation;

public static class TenantRutRules
{
    public const int MaxRuts = 10;

    private const string _rutPattern = "^[0-9]{9,10}$";

    public static IRuleBuilderOptions<T, IReadOnlyList<string>?> ValidRutList<T>(this IRuleBuilder<T, IReadOnlyList<string>?> rule) =>
        rule.Must(ruts => ruts is null || ruts.Count <= MaxRuts).WithMessage(Message.TenantRutsTooMany)
            .Must(HaveNoDuplicates).WithMessage(Message.TenantRutsDuplicated);

    public static IRuleBuilderOptions<T, string> ValidRut<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage(Message.TenantRutRequired)
            .Matches(_rutPattern).WithMessage(Message.TenantRutInvalid);

    private static bool HaveNoDuplicates(IReadOnlyList<string>? ruts) =>
        ruts is null || ruts.Where(rut => !string.IsNullOrWhiteSpace(rut))
            .GroupBy(rut => rut.Trim(), StringComparer.OrdinalIgnoreCase)
            .All(group => group.Count() == 1);
}

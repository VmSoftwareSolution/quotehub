using System.Globalization;

namespace QuoteHub.Application.Common.Formatting;

public static class QuoteNumberFormat
{
    public static string ToDisplay(int number) => number.ToString("000", CultureInfo.InvariantCulture);

    public static string ToFileName(int number) => $"cuenta-de-cobro-{ToDisplay(number)}.pdf";
}

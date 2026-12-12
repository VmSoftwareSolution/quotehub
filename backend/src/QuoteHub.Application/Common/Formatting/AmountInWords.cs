using System.Globalization;

namespace QuoteHub.Application.Common.Formatting;

public static class AmountInWords
{
    private const long _million = 1_000_000;
    private const int _thousand = 1_000;

    private static readonly string[] _belowThirty =
    [
        "", "un", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve",
        "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve",
        "veinte", "veintiún", "veintidós", "veintitrés", "veinticuatro", "veinticinco", "veintiséis", "veintisiete", "veintiocho", "veintinueve",
    ];

    private static readonly string[] _tens = ["", "", "", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"];

    private static readonly string[] _hundreds =
    [
        "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos",
    ];

    public static string ToPesos(decimal amount)
    {
        var pesos = (long)decimal.Truncate(amount);
        var cents = (int)decimal.Round((amount - pesos) * 100);
        var words = pesos == 0 ? "cero" : Words(pesos);
        var connector = pesos >= _million && pesos % _million == 0 ? " de" : string.Empty;
        var currency = pesos == 1 ? "peso" : "pesos";
        var centsText = cents > 0 ? $" con {cents.ToString("00", CultureInfo.InvariantCulture)}/100" : string.Empty;

        return $"{words}{connector} {currency}{centsText} moneda corriente (m/cte.)".ToUpper(new CultureInfo("es-CO"));
    }

    private static string Words(long number)
    {
        if (number < _million)
        {
            return BelowMillion((int)number);
        }

        var millions = number / _million;
        var rest = (int)(number % _million);
        var millionsText = millions == 1 ? "un millón" : $"{BelowMillion((int)millions)} millones";

        return rest == 0 ? millionsText : $"{millionsText} {BelowMillion(rest)}";
    }

    private static string BelowMillion(int number)
    {
        var thousands = number / _thousand;
        var rest = number % _thousand;
        var thousandsText = thousands switch
        {
            0 => string.Empty,
            1 => "mil",
            _ => $"{BelowThousand(thousands)} mil",
        };

        return Join(thousandsText, BelowThousand(rest));
    }

    private static string BelowThousand(int number)
    {
        if (number == 100)
        {
            return "cien";
        }

        return Join(_hundreds[number / 100], BelowHundred(number % 100));
    }

    private static string BelowHundred(int number)
    {
        if (number < _belowThirty.Length)
        {
            return _belowThirty[number];
        }

        var units = number % 10;
        return units == 0 ? _tens[number / 10] : $"{_tens[number / 10]} y {_belowThirty[units]}";
    }

    private static string Join(string left, string right) =>
        string.IsNullOrEmpty(left) ? right : string.IsNullOrEmpty(right) ? left : $"{left} {right}";
}

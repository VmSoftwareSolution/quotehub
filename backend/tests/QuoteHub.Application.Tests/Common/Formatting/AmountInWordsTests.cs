using QuoteHub.Application.Common.Formatting;

namespace QuoteHub.Application.Tests.Common.Formatting;

public class AmountInWordsTests
{
    [Theory]
    [InlineData("0", "CERO PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1", "UN PESO MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("21", "VEINTIÚN PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("100", "CIEN PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("101", "CIENTO UN PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1000", "MIL PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("21500", "VEINTIÚN MIL QUINIENTOS PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1000000", "UN MILLÓN DE PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1500000", "UN MILLÓN QUINIENTOS MIL PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("2000000", "DOS MILLONES DE PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("3456789", "TRES MILLONES CUATROCIENTOS CINCUENTA Y SEIS MIL SETECIENTOS OCHENTA Y NUEVE PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1000000000", "MIL MILLONES DE PESOS MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("1750000.50", "UN MILLÓN SETECIENTOS CINCUENTA MIL PESOS CON 50/100 MONEDA CORRIENTE (M/CTE.)")]
    [InlineData("0.05", "CERO PESOS CON 05/100 MONEDA CORRIENTE (M/CTE.)")]
    public void ToPesos_WritesTheAmountInSpanish(string amount, string expected)
    {
        Assert.Equal(expected, AmountInWords.ToPesos(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)));
    }
}

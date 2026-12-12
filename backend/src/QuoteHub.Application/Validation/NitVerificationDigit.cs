namespace QuoteHub.Application.Validation;

public static class NitVerificationDigit
{
    private static readonly int[] _weights = [3, 7, 13, 17, 19, 23, 29, 37, 41, 43, 47, 53, 59, 67, 71];

    public static int Calculate(string nit)
    {
        if (nit.Length is 0 || nit.Length > _weights.Length || !nit.All(char.IsAsciiDigit))
        {
            throw new ArgumentException($"A NIT must have between 1 and {_weights.Length} digits.", nameof(nit));
        }

        var sum = 0;
        for (var position = 0; position < nit.Length; position++)
        {
            var digit = nit[nit.Length - 1 - position] - '0';
            sum += digit * _weights[position];
        }

        var remainder = sum % 11;
        return remainder > 1 ? 11 - remainder : remainder;
    }
}

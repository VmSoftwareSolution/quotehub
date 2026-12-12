namespace QuoteHub.Infrastructure.Persistence;

internal static class LikePattern
{
    public static string Contains(string value) => $"%{Escape(value)}%";

    private static string Escape(string value) =>
        value.Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal);
}

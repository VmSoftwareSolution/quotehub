using Microsoft.Extensions.Primitives;

namespace QuoteHub.Api.Filters;

internal static class SnakeCaseBindingNames
{
    public static Dictionary<string, StringValues> From(IEnumerable<KeyValuePair<string, StringValues>> values)
    {
        var bindingValues = new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in values)
        {
            var bindingName = key.Replace("_", string.Empty, StringComparison.Ordinal);
            bindingValues[bindingName] = bindingValues.TryGetValue(bindingName, out var existing) ? StringValues.Concat(existing, value) : value;
        }

        return bindingValues;
    }
}

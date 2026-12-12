using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Primitives;

namespace QuoteHub.Api.Filters;

public sealed class SnakeCaseQueryStringValueProviderFactory : IValueProviderFactory
{
    public Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var query = context.ActionContext.HttpContext.Request.Query;
        if (query.Count > 0)
        {
            context.ValueProviders.Add(new QueryStringValueProvider(BindingSource.Query, ToBindingNames(query), CultureInfo.InvariantCulture));
        }

        return Task.CompletedTask;
    }

    private static QueryCollection ToBindingNames(IQueryCollection query)
    {
        var values = new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in query)
        {
            var bindingName = key.Replace("_", string.Empty, StringComparison.Ordinal);
            values[bindingName] = values.TryGetValue(bindingName, out var existing) ? StringValues.Concat(existing, value) : value;
        }

        return new QueryCollection(values);
    }
}

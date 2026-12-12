using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace QuoteHub.Api.Filters;

public sealed class SnakeCaseQueryStringValueProviderFactory : IValueProviderFactory
{
    public Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var query = context.ActionContext.HttpContext.Request.Query;
        if (query.Count > 0)
        {
            var bindingQuery = new QueryCollection(SnakeCaseBindingNames.From(query));
            context.ValueProviders.Add(new QueryStringValueProvider(BindingSource.Query, bindingQuery, CultureInfo.InvariantCulture));
        }

        return Task.CompletedTask;
    }
}

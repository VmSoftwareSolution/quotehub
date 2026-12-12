using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace QuoteHub.Api.Filters;

public sealed class SnakeCaseFormValueProviderFactory : IValueProviderFactory
{
    public async Task CreateValueProviderAsync(ValueProviderFactoryContext context)
    {
        var request = context.ActionContext.HttpContext.Request;
        if (!request.HasFormContentType)
        {
            return;
        }

        var form = await request.ReadFormAsync(context.ActionContext.HttpContext.RequestAborted);
        var bindingForm = new FormCollection(SnakeCaseBindingNames.From(form), form.Files);
        context.ValueProviders.Add(new FormValueProvider(BindingSource.Form, bindingForm, CultureInfo.InvariantCulture));
    }
}

using QuoteHub.Api.Filters;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace QuoteHub.Api.Configurations;

public static class OpenApiConfiguration
{
    private const string _documentUrl = "/openapi/v1.json";

    public static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services) =>
        services.AddOpenApi(options => options
            .AddDocumentTransformer<BearerSecuritySchemeTransformer>()
            .AddOperationTransformer<CorrelationIdHeaderTransformer>());
    public static WebApplication UseOpenApiDocumentation(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>("Swagger:Enabled"))
        {
            return app;
        }

        app.MapOpenApi(_documentUrl).AllowAnonymous();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(_documentUrl, "QuoteHub API");
            options.DocumentTitle = "QuoteHub API";
            options.DocExpansion(DocExpansion.None);
        });

        return app;
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using QuoteHub.Api.Filters;
using QuoteHub.Api.Middlewares;

namespace QuoteHub.Api.Configurations;

public static class DependencyInjectionConfiguration
{
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                options.ValueProviderFactories.RemoveType<QueryStringValueProviderFactory>();
                options.ValueProviderFactories.Add(new SnakeCaseQueryStringValueProviderFactory());
                options.ValueProviderFactories.RemoveType<FormValueProviderFactory>();
                options.ValueProviderFactories.RemoveType<JQueryFormValueProviderFactory>();
                options.ValueProviderFactories.Add(new SnakeCaseFormValueProviderFactory());
            })
            .AddJsonOptions(options => JsonConfiguration.Apply(options.JsonSerializerOptions));
        services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = InvalidModelStateResponse.Create);

        services.ConfigureHttpJsonOptions(options => JsonConfiguration.Apply(options.SerializerOptions));

        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var extensions = context.ProblemDetails.Extensions;
            if (extensions.Remove("traceId", out var traceId))
            {
                extensions["trace_id"] = traceId;
            }

            extensions["correlation_id"] = CorrelationIdMiddleware.Get(context.HttpContext);
        });
        services.AddExceptionHandler<ApiExceptionHandler>();

        return services
            .AddKeycloakAuthentication(configuration)
            .AddFrontendCors(configuration)
            .AddOpenApiDocumentation();
    }
}

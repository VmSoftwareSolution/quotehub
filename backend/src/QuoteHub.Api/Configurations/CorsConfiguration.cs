using Microsoft.Net.Http.Headers;
using QuoteHub.Api.Middlewares;

namespace QuoteHub.Api.Configurations;

public static class CorsConfiguration
{
    public const string PolicyName = "Frontend";

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        return services.AddCors(options => options.AddPolicy(PolicyName, policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders(CorrelationIdMiddleware.HeaderName, HeaderNames.ContentDisposition)));
    }
}

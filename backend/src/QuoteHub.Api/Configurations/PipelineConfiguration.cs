using QuoteHub.Api.Middlewares;

namespace QuoteHub.Api.Configurations;

public static class PipelineConfiguration
{
    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        app.UseCors(CorsConfiguration.PolicyName);
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseOpenApiDocumentation();
        app.MapHealthEndpoints();
        app.MapControllers();

        return app;
    }
}

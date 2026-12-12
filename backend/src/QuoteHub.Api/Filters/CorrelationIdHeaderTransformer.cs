using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using QuoteHub.Api.Middlewares;

namespace QuoteHub.Api.Filters;

internal sealed class CorrelationIdHeaderTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = CorrelationIdMiddleware.HeaderName,
            In = ParameterLocation.Header,
            Required = false,
            Description = "Id para correlacionar la petición en los logs. Si no se envía, la API genera uno y lo devuelve en la respuesta.",
            Schema = new OpenApiSchema { Type = JsonSchemaType.String },
        });

        return Task.CompletedTask;
    }
}

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Behaviours;
using QuoteHub.Application.Validation;

namespace QuoteHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        ValidationConventions.Apply();
        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        AddRequestHandlers(services, assembly.GetTypes());

        return services;
    }

    private static void AddRequestHandlers(IServiceCollection services, IEnumerable<Type> types)
    {
        var handlers = types
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                .Select(contract => (contract, type)));

        foreach (var (contract, implementation) in handlers)
        {
            services.AddScoped(contract, implementation);
        }
    }
}

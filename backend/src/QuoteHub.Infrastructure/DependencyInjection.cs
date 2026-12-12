using Amazon.Runtime;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using QuoteHub.Application.Interfaces;
using QuoteHub.Infrastructure.HealthChecks;
using QuoteHub.Infrastructure.Identity;
using QuoteHub.Infrastructure.Pdf;
using QuoteHub.Infrastructure.Persistence;
using QuoteHub.Infrastructure.Persistence.Repositories;
using QuoteHub.Infrastructure.Security;
using QuoteHub.Infrastructure.Storage;

namespace QuoteHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddSensitiveDataProtection(configuration)
            .AddPersistence(configuration)
            .AddKeycloak(configuration)
            .AddPdfRendering()
            .AddFileStorage(configuration)
            .AddDependencyHealthChecks();
    }

    private static IServiceCollection AddDependencyHealthChecks(this IServiceCollection services)
    {
        services.AddHttpClient(KeycloakHealthCheck.HttpClientName, client => client.Timeout = TimeSpan.FromSeconds(5));

        services.AddHealthChecks()
            .AddDbContextCheck<QuoteHubDbContext>("postgres", tags: [HealthCheckTags.Ready])
            .AddCheck<KeycloakHealthCheck>("keycloak", tags: [HealthCheckTags.Ready]);

        return services;
    }

    private static IServiceCollection AddSensitiveDataProtection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EncryptionOptions>()
            .Bind(configuration.GetSection(EncryptionOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<SensitiveDataProtector>();

        return services;
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("QuoteHub")
            ?? throw new InvalidOperationException("Connection string 'QuoteHub' is not configured.");

        services.AddDbContext<QuoteHubDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<QuoteHubDbContext>());
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<ITenantUserRepository, TenantUserRepository>();
        services.AddScoped<IQuoteReasonRepository, QuoteReasonRepository>();
        services.AddScoped<ITenantBillingProfileRepository, TenantBillingProfileRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<IQuoteDocumentRepository, QuoteDocumentRepository>();

        return services;
    }

    private static IServiceCollection AddPdfRendering(this IServiceCollection services)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        services.AddSingleton<IQuotePdfRenderer, QuotePdfRenderer>();

        return services;
    }

    private static IServiceCollection AddFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<StorageOptions>()
            .Bind(configuration.GetSection(StorageOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            var config = new AmazonS3Config
            {
                ServiceURL = options.ServiceUrl,
                AuthenticationRegion = options.Region,
                ForcePathStyle = options.ForcePathStyle,
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
            };

            return new AmazonS3Client(new BasicAWSCredentials(options.AccessKey, options.SecretKey), config);
        });
        services.AddSingleton<IFileStorage, S3FileStorage>();

        return services;
    }

    private static IServiceCollection AddKeycloak(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<KeycloakOptions>()
            .Bind(configuration.GetSection(KeycloakOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient(KeycloakAdminTokenProvider.HttpClientName);
        services.AddSingleton<KeycloakAdminTokenProvider>();
        services.AddTransient<KeycloakAdminAuthHandler>();

        services.AddHttpClient<IIdentityProvider, KeycloakIdentityProvider>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<KeycloakOptions>>().Value;
                client.BaseAddress = new Uri($"{options.BaseUrl.TrimEnd('/')}/admin/realms/{options.Realm}/");
            })
            .AddHttpMessageHandler<KeycloakAdminAuthHandler>();

        return services;
    }
}

using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

namespace QuoteHub.Api.Tests;

/// <summary>
/// Runs the real HTTP pipeline (controllers, sender, validation behaviour, exception handler) with the
/// use-case handler replaced, so the tests cover everything between the wire and the application layer.
/// </summary>
public sealed class QuoteHubApiFactory : WebApplicationFactory<Program>
{
    public IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>> CreateTenantHandler { get; } =
        Substitute.For<IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>>>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:QuoteHub", "Host=unused;Database=unused");
        builder.UseSetting("Keycloak:BaseUrl", "https://keycloak.test");
        builder.UseSetting("Keycloak:AdminClientSecret", "unused");
        builder.UseSetting("Encryption:Keys:v1", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        builder.UseSetting("Encryption:LookupHashKey", Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, null);

            services.RemoveAll<IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>>>();
            services.AddSingleton(CreateTenantHandler);
        });
    }

    public HttpClient CreateClientWithRoles(string roles)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RolesHeader, roles);
        return client;
    }
}

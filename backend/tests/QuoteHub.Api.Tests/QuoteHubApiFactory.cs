using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using QuoteHub.Application.Abstractions.Messaging;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Commands;
using QuoteHub.Application.Features.Tenants.DeleteTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Dtos;
using QuoteHub.Application.Features.Tenants.GetTenant.Queries;
using QuoteHub.Application.Features.Tenants.ListTenants.Dtos;
using QuoteHub.Application.Features.Tenants.ListTenants.Queries;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Dtos;
using QuoteHub.Application.Features.Users.CreateUser.Commands;
using QuoteHub.Application.Features.Users.CreateUser.Dtos;
using QuoteHub.Application.Features.Users.DeleteUser.Commands;
using QuoteHub.Application.Features.Users.DeleteUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Dtos;
using QuoteHub.Application.Features.Users.GetUser.Queries;
using QuoteHub.Application.Features.Users.ListUsers.Dtos;
using QuoteHub.Application.Features.Users.ListUsers.Queries;
using QuoteHub.Application.Features.Users.RegisterSignIn.Commands;
using QuoteHub.Application.Features.Users.RegisterSignIn.Dtos;
using QuoteHub.Application.Features.Users.UpdateUser.Commands;
using QuoteHub.Application.Features.Users.UpdateUser.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Dtos;
using QuoteHub.Application.Features.Workspaces.ListMyWorkspaces.Queries;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Api.Tests;

public sealed class QuoteHubApiFactory : WebApplicationFactory<Program>
{
    public IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>> CreateTenantHandler { get; } =
        Substitute.For<IRequestHandler<CreateTenantCommand, ResultDto<CreateTenantResponseDto>>>();

    public IRequestHandler<ListTenantsQuery, ResultDto<PagedResultDto<TenantSummaryDto>>> ListTenantsHandler { get; } =
        Substitute.For<IRequestHandler<ListTenantsQuery, ResultDto<PagedResultDto<TenantSummaryDto>>>>();

    public IRequestHandler<GetTenantQuery, ResultDto<TenantDetailDto>> GetTenantHandler { get; } =
        Substitute.For<IRequestHandler<GetTenantQuery, ResultDto<TenantDetailDto>>>();

    public IRequestHandler<UpdateTenantCommand, ResultDto<UpdateTenantResponseDto>> UpdateTenantHandler { get; } =
        Substitute.For<IRequestHandler<UpdateTenantCommand, ResultDto<UpdateTenantResponseDto>>>();

    public IRequestHandler<DeleteTenantCommand, ResultDto<DeleteTenantResponseDto>> DeleteTenantHandler { get; } =
        Substitute.For<IRequestHandler<DeleteTenantCommand, ResultDto<DeleteTenantResponseDto>>>();

    public IRequestHandler<ListMyWorkspacesQuery, ResultDto<IReadOnlyList<WorkspaceDto>>> ListMyWorkspacesHandler { get; } =
        Substitute.For<IRequestHandler<ListMyWorkspacesQuery, ResultDto<IReadOnlyList<WorkspaceDto>>>>();

    public IRequestHandler<RegisterSignInCommand, ResultDto<RegisterSignInResponseDto>> RegisterSignInHandler { get; } =
        Substitute.For<IRequestHandler<RegisterSignInCommand, ResultDto<RegisterSignInResponseDto>>>();

    public IRequestHandler<CreateUserCommand, ResultDto<CreateUserResponseDto>> CreateUserHandler { get; } =
        Substitute.For<IRequestHandler<CreateUserCommand, ResultDto<CreateUserResponseDto>>>();

    public IRequestHandler<ListUsersQuery, ResultDto<PagedResultDto<UserSummaryDto>>> ListUsersHandler { get; } =
        Substitute.For<IRequestHandler<ListUsersQuery, ResultDto<PagedResultDto<UserSummaryDto>>>>();

    public IRequestHandler<GetUserQuery, ResultDto<UserDetailDto>> GetUserHandler { get; } =
        Substitute.For<IRequestHandler<GetUserQuery, ResultDto<UserDetailDto>>>();

    public IRequestHandler<UpdateUserCommand, ResultDto<UpdateUserResponseDto>> UpdateUserHandler { get; } =
        Substitute.For<IRequestHandler<UpdateUserCommand, ResultDto<UpdateUserResponseDto>>>();

    public IRequestHandler<DeleteUserCommand, ResultDto<DeleteUserResponseDto>> DeleteUserHandler { get; } =
        Substitute.For<IRequestHandler<DeleteUserCommand, ResultDto<DeleteUserResponseDto>>>();

    public ITenantRepository TenantRepository { get; } = Substitute.For<ITenantRepository>();

    public ITenantUserRepository TenantUserRepository { get; } = Substitute.For<ITenantUserRepository>();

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
            services.RemoveAll<IRequestHandler<ListTenantsQuery, ResultDto<PagedResultDto<TenantSummaryDto>>>>();
            services.AddSingleton(ListTenantsHandler);
            services.RemoveAll<IRequestHandler<GetTenantQuery, ResultDto<TenantDetailDto>>>();
            services.AddSingleton(GetTenantHandler);
            services.RemoveAll<IRequestHandler<UpdateTenantCommand, ResultDto<UpdateTenantResponseDto>>>();
            services.AddSingleton(UpdateTenantHandler);
            services.RemoveAll<IRequestHandler<DeleteTenantCommand, ResultDto<DeleteTenantResponseDto>>>();
            services.AddSingleton(DeleteTenantHandler);
            services.RemoveAll<IRequestHandler<ListMyWorkspacesQuery, ResultDto<IReadOnlyList<WorkspaceDto>>>>();
            services.AddSingleton(ListMyWorkspacesHandler);
            services.RemoveAll<IRequestHandler<RegisterSignInCommand, ResultDto<RegisterSignInResponseDto>>>();
            services.AddSingleton(RegisterSignInHandler);
            services.RemoveAll<IRequestHandler<CreateUserCommand, ResultDto<CreateUserResponseDto>>>();
            services.AddSingleton(CreateUserHandler);
            services.RemoveAll<IRequestHandler<ListUsersQuery, ResultDto<PagedResultDto<UserSummaryDto>>>>();
            services.AddSingleton(ListUsersHandler);
            services.RemoveAll<IRequestHandler<GetUserQuery, ResultDto<UserDetailDto>>>();
            services.AddSingleton(GetUserHandler);
            services.RemoveAll<IRequestHandler<UpdateUserCommand, ResultDto<UpdateUserResponseDto>>>();
            services.AddSingleton(UpdateUserHandler);
            services.RemoveAll<IRequestHandler<DeleteUserCommand, ResultDto<DeleteUserResponseDto>>>();
            services.AddSingleton(DeleteUserHandler);
            services.RemoveAll<ITenantRepository>();
            services.AddSingleton(TenantRepository);
            services.RemoveAll<ITenantUserRepository>();
            services.AddSingleton(TenantUserRepository);
        });
    }

    public HttpClient CreateClientWithRoles(string roles)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.RolesHeader, roles);
        return client;
    }

    public HttpClient CreateClientFor(string subject, string roles)
    {
        var client = CreateClientWithRoles(roles);
        client.DefaultRequestHeaders.Add(TestAuthHandler.SubjectHeader, subject);
        return client;
    }
}

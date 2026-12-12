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
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;
using QuoteHub.Application.Features.Clients.CreateClient.Commands;
using QuoteHub.Application.Features.Clients.CreateClient.Dtos;
using QuoteHub.Application.Features.Clients.DeleteClient.Commands;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Dtos;
using QuoteHub.Application.Features.Clients.GetClient.Queries;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Features.Clients.ListClients.Queries;
using QuoteHub.Application.Features.Clients.UpdateClient.Commands;
using QuoteHub.Application.Features.Clients.UpdateClient.Dtos;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.CreateQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.DeleteQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Dtos;
using QuoteHub.Application.Features.QuoteReasons.GetQuoteReason.Queries;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Dtos;
using QuoteHub.Application.Features.QuoteReasons.ListQuoteReasons.Queries;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Commands;
using QuoteHub.Application.Features.QuoteReasons.UpdateQuoteReason.Dtos;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Commands;
using QuoteHub.Application.Features.Quotes.ChangeQuoteStatus.Dtos;
using QuoteHub.Application.Features.Quotes.CreateQuote.Commands;
using QuoteHub.Application.Features.Quotes.CreateQuote.Dtos;
using QuoteHub.Application.Features.Quotes.GetQuote.Dtos;
using QuoteHub.Application.Features.Quotes.GetQuote.Queries;
using QuoteHub.Application.Features.Quotes.ListQuotes.Dtos;
using QuoteHub.Application.Features.Quotes.ListQuotes.Queries;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Commands;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Dtos;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Commands;
using QuoteHub.Application.Features.Quotes.UpdateQuote.Dtos;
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

    public IRequestHandler<CreateQuoteReasonCommand, ResultDto<CreateQuoteReasonResponseDto>> CreateQuoteReasonHandler { get; } =
        Substitute.For<IRequestHandler<CreateQuoteReasonCommand, ResultDto<CreateQuoteReasonResponseDto>>>();

    public IRequestHandler<ListQuoteReasonsQuery, ResultDto<PagedResultDto<QuoteReasonSummaryDto>>> ListQuoteReasonsHandler { get; } =
        Substitute.For<IRequestHandler<ListQuoteReasonsQuery, ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>>();

    public IRequestHandler<GetQuoteReasonQuery, ResultDto<QuoteReasonDetailDto>> GetQuoteReasonHandler { get; } =
        Substitute.For<IRequestHandler<GetQuoteReasonQuery, ResultDto<QuoteReasonDetailDto>>>();

    public IRequestHandler<UpdateQuoteReasonCommand, ResultDto<UpdateQuoteReasonResponseDto>> UpdateQuoteReasonHandler { get; } =
        Substitute.For<IRequestHandler<UpdateQuoteReasonCommand, ResultDto<UpdateQuoteReasonResponseDto>>>();

    public IRequestHandler<DeleteQuoteReasonCommand, ResultDto<DeleteQuoteReasonResponseDto>> DeleteQuoteReasonHandler { get; } =
        Substitute.For<IRequestHandler<DeleteQuoteReasonCommand, ResultDto<DeleteQuoteReasonResponseDto>>>();

    public IRequestHandler<CreateClientCommand, ResultDto<CreateClientResponseDto>> CreateClientHandler { get; } =
        Substitute.For<IRequestHandler<CreateClientCommand, ResultDto<CreateClientResponseDto>>>();

    public IRequestHandler<ListClientsQuery, ResultDto<PagedResultDto<ClientSummaryDto>>> ListClientsHandler { get; } =
        Substitute.For<IRequestHandler<ListClientsQuery, ResultDto<PagedResultDto<ClientSummaryDto>>>>();

    public IRequestHandler<GetClientQuery, ResultDto<ClientDetailDto>> GetClientHandler { get; } =
        Substitute.For<IRequestHandler<GetClientQuery, ResultDto<ClientDetailDto>>>();

    public IRequestHandler<UpdateClientCommand, ResultDto<UpdateClientResponseDto>> UpdateClientHandler { get; } =
        Substitute.For<IRequestHandler<UpdateClientCommand, ResultDto<UpdateClientResponseDto>>>();

    public IRequestHandler<DeleteClientCommand, ResultDto<DeleteClientResponseDto>> DeleteClientHandler { get; } =
        Substitute.For<IRequestHandler<DeleteClientCommand, ResultDto<DeleteClientResponseDto>>>();

    public IRequestHandler<GetBillingProfileQuery, ResultDto<BillingProfileDto>> GetBillingProfileHandler { get; } =
        Substitute.For<IRequestHandler<GetBillingProfileQuery, ResultDto<BillingProfileDto>>>();

    public IRequestHandler<UpdateBillingProfileCommand, ResultDto<UpdateBillingProfileResponseDto>> UpdateBillingProfileHandler { get; } =
        Substitute.For<IRequestHandler<UpdateBillingProfileCommand, ResultDto<UpdateBillingProfileResponseDto>>>();

    public IRequestHandler<CreateQuoteCommand, ResultDto<CreateQuoteResponseDto>> CreateQuoteHandler { get; } =
        Substitute.For<IRequestHandler<CreateQuoteCommand, ResultDto<CreateQuoteResponseDto>>>();

    public IRequestHandler<ListQuotesQuery, ResultDto<PagedResultDto<QuoteSummaryDto>>> ListQuotesHandler { get; } =
        Substitute.For<IRequestHandler<ListQuotesQuery, ResultDto<PagedResultDto<QuoteSummaryDto>>>>();

    public IRequestHandler<GetQuoteQuery, ResultDto<QuoteDetailDto>> GetQuoteHandler { get; } =
        Substitute.For<IRequestHandler<GetQuoteQuery, ResultDto<QuoteDetailDto>>>();

    public IRequestHandler<UpdateQuoteCommand, ResultDto<UpdateQuoteResponseDto>> UpdateQuoteHandler { get; } =
        Substitute.For<IRequestHandler<UpdateQuoteCommand, ResultDto<UpdateQuoteResponseDto>>>();

    public IRequestHandler<RegisterPaymentCommand, ResultDto<RegisterPaymentResponseDto>> RegisterPaymentHandler { get; } =
        Substitute.For<IRequestHandler<RegisterPaymentCommand, ResultDto<RegisterPaymentResponseDto>>>();

    public IRequestHandler<ChangeQuoteStatusCommand, ResultDto<ChangeQuoteStatusResponseDto>> ChangeQuoteStatusHandler { get; } =
        Substitute.For<IRequestHandler<ChangeQuoteStatusCommand, ResultDto<ChangeQuoteStatusResponseDto>>>();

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
        builder.UseSetting("Storage:ServiceUrl", "http://localhost:9000");
        builder.UseSetting("Storage:Bucket", "test");
        builder.UseSetting("Storage:AccessKey", "test");
        builder.UseSetting("Storage:SecretKey", "test");
        builder.UseSetting("Storage:Region", "us-east-1");
        builder.UseSetting("Storage:ForcePathStyle", "true");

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
            services.RemoveAll<IRequestHandler<CreateQuoteReasonCommand, ResultDto<CreateQuoteReasonResponseDto>>>();
            services.AddSingleton(CreateQuoteReasonHandler);
            services.RemoveAll<IRequestHandler<ListQuoteReasonsQuery, ResultDto<PagedResultDto<QuoteReasonSummaryDto>>>>();
            services.AddSingleton(ListQuoteReasonsHandler);
            services.RemoveAll<IRequestHandler<GetQuoteReasonQuery, ResultDto<QuoteReasonDetailDto>>>();
            services.AddSingleton(GetQuoteReasonHandler);
            services.RemoveAll<IRequestHandler<UpdateQuoteReasonCommand, ResultDto<UpdateQuoteReasonResponseDto>>>();
            services.AddSingleton(UpdateQuoteReasonHandler);
            services.RemoveAll<IRequestHandler<DeleteQuoteReasonCommand, ResultDto<DeleteQuoteReasonResponseDto>>>();
            services.AddSingleton(DeleteQuoteReasonHandler);
            services.RemoveAll<IRequestHandler<CreateClientCommand, ResultDto<CreateClientResponseDto>>>();
            services.AddSingleton(CreateClientHandler);
            services.RemoveAll<IRequestHandler<ListClientsQuery, ResultDto<PagedResultDto<ClientSummaryDto>>>>();
            services.AddSingleton(ListClientsHandler);
            services.RemoveAll<IRequestHandler<GetClientQuery, ResultDto<ClientDetailDto>>>();
            services.AddSingleton(GetClientHandler);
            services.RemoveAll<IRequestHandler<UpdateClientCommand, ResultDto<UpdateClientResponseDto>>>();
            services.AddSingleton(UpdateClientHandler);
            services.RemoveAll<IRequestHandler<DeleteClientCommand, ResultDto<DeleteClientResponseDto>>>();
            services.AddSingleton(DeleteClientHandler);
            services.RemoveAll<IRequestHandler<GetBillingProfileQuery, ResultDto<BillingProfileDto>>>();
            services.AddSingleton(GetBillingProfileHandler);
            services.RemoveAll<IRequestHandler<UpdateBillingProfileCommand, ResultDto<UpdateBillingProfileResponseDto>>>();
            services.AddSingleton(UpdateBillingProfileHandler);
            services.RemoveAll<IRequestHandler<CreateQuoteCommand, ResultDto<CreateQuoteResponseDto>>>();
            services.AddSingleton(CreateQuoteHandler);
            services.RemoveAll<IRequestHandler<ListQuotesQuery, ResultDto<PagedResultDto<QuoteSummaryDto>>>>();
            services.AddSingleton(ListQuotesHandler);
            services.RemoveAll<IRequestHandler<GetQuoteQuery, ResultDto<QuoteDetailDto>>>();
            services.AddSingleton(GetQuoteHandler);
            services.RemoveAll<IRequestHandler<UpdateQuoteCommand, ResultDto<UpdateQuoteResponseDto>>>();
            services.AddSingleton(UpdateQuoteHandler);
            services.RemoveAll<IRequestHandler<ChangeQuoteStatusCommand, ResultDto<ChangeQuoteStatusResponseDto>>>();
            services.AddSingleton(ChangeQuoteStatusHandler);
            services.AddSingleton(RegisterPaymentHandler);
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

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class BillingProfileControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/tenants/{tenantId}/billing-profile";

    private static object Profile(string bankAccountNumber = "123-456789-01") => new
    {
        document_issue_place = "Bogotá",
        economic_activities = "6201",
        tax_regime = "No responsable de IVA",
        address = "Carrera 15 # 93-60",
        city = "Bogotá",
        phone = "3104445566",
        email = "cobros@acme.co",
        bank_name = "Bancolombia",
        bank_account_type = "corriente",
        bank_account_number = bankAccountNumber,
        declarations = "No soy responsable de IVA.",
    };

    private static readonly BillingIssuerDto _issuer = new()
    {
        PersonType = PersonType.Juridica,
        DisplayName = "Acme",
        LegalName = "Acme S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = "800197268",
        VerificationDigit = 4,
    };

    public static TheoryData<string> Methods() => ["GET", "PUT"];

    public static TheoryData<UserRole> TenantRoles() => new() { UserRole.Admin, UserRole.Supervisor, UserRole.Vendedor };

    public static TheoryData<UserRole> NonAdminRoles() => new() { UserRole.Supervisor, UserRole.Vendedor };

    private static HttpRequestMessage Request(string method, Guid tenantId) =>
        new(new HttpMethod(method), Route(tenantId)) { Content = method == "PUT" ? JsonContent.Create(Profile()) : null };

    private HttpClient MemberOf(Guid tenantId, UserRole role = UserRole.Vendedor)
    {
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.TenantUserRepository.FindActiveRoleAsync(tenantId, subject, Arg.Any<CancellationToken>()).Returns(role);
        return _factory.CreateClientFor(subject, role.ToString().ToLowerInvariant());
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public async Task AnyEndpoint_WithoutToken_Returns401(string method)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Methods))]
    public async Task AnyEndpoint_MemberOfAnotherTenant_Returns403(string method)
    {
        var response = await MemberOf(Guid.CreateVersion7(), UserRole.Admin).SendAsync(Request(method, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(TenantRoles))]
    public async Task Get_AnyRoleOfTheTenant_Returns200WithIssuerAndProfile(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var profile = new BillingProfileDetailDto
        {
            EconomicActivities = "6201",
            TaxRegime = "No responsable de IVA",
            Address = "Carrera 15 # 93-60",
            City = "Bogotá",
            Phone = "3104445566",
            Email = "cobros@acme.co",
            BankName = "Bancolombia",
            BankAccountType = BankAccountType.Ahorros,
            BankAccountNumber = "123-456789-01",
            Declarations = "No soy responsable de IVA.",
            UpdatedAt = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero),
        };
        _factory.GetBillingProfileHandler.Handle(Arg.Is<GetBillingProfileQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<BillingProfileDto>.Success(new BillingProfileDto { Issuer = _issuer, Profile = profile }, Message.BillingProfileRetrieved));

        var response = await MemberOf(tenantId, role).GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("juridica", results.GetProperty("issuer").GetProperty("person_type").GetString());
        Assert.Equal("nit", results.GetProperty("issuer").GetProperty("document_type").GetString());
        Assert.Equal(4, results.GetProperty("issuer").GetProperty("verification_digit").GetInt32());
        Assert.Equal("ahorros", results.GetProperty("profile").GetProperty("bank_account_type").GetString());
        Assert.Equal("123-456789-01", results.GetProperty("profile").GetProperty("bank_account_number").GetString());
    }

    [Fact]
    public async Task Get_TenantWithoutProfile_ReturnsNullProfile()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.GetBillingProfileHandler.Handle(Arg.Is<GetBillingProfileQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<BillingProfileDto>.Success(new BillingProfileDto { Issuer = _issuer }, Message.BillingProfileRetrieved));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal(JsonValueKind.Null, results.GetProperty("profile").ValueKind);
    }

    [Fact]
    public async Task Get_UnknownTenant_Returns404()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.GetBillingProfileHandler.Handle(Arg.Is<GetBillingProfileQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.BillingProfileTenantNotFound, Message.BillingProfileTenantNotFound));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCode.BillingProfileTenantNotFound, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Update_AsAdmin_Returns200AndSendsSnakeCaseEnum()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.UpdateBillingProfileHandler.Handle(Arg.Is<UpdateBillingProfileCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateBillingProfileResponseDto>.Success(new UpdateBillingProfileResponseDto(tenantId), Message.BillingProfileSaved));

        var response = await MemberOf(tenantId, UserRole.Admin).PutAsJsonAsync(Route(tenantId), Profile());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.BillingProfileSaved, body.GetProperty("message").GetString());
        Assert.Equal(tenantId, body.GetProperty("results").GetProperty("tenant_id").GetGuid());
        await _factory.UpdateBillingProfileHandler.Received(1).Handle(
            Arg.Is<UpdateBillingProfileCommand>(c => c.TenantId == tenantId
                && c.Profile.BankAccountType == BankAccountType.Corriente
                && c.Profile.BankAccountNumber == "123-456789-01"
                && c.Profile.DocumentIssuePlace == "Bogotá"),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(NonAdminRoles))]
    public async Task Update_NotAdmin_Returns403(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId, role).PutAsJsonAsync(Route(tenantId), Profile());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        await _factory.UpdateBillingProfileHandler.DidNotReceive().Handle(
            Arg.Is<UpdateBillingProfileCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_InvalidBankAccount_Returns400OnBankAccountNumber()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId, UserRole.Admin).PutAsJsonAsync(Route(tenantId), Profile(bankAccountNumber: "12a"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(
            Message.BillingProfileBankAccountNumberInvalid, problem.GetProperty("errors").GetProperty("bank_account_number")[0].GetString());
    }

    [Fact]
    public async Task Update_UnknownBankAccountType_Returns400()
    {
        var tenantId = Guid.CreateVersion7();
        var body = new
        {
            economic_activities = "6201",
            tax_regime = "No responsable de IVA",
            address = "Carrera 15",
            city = "Bogotá",
            phone = "3104445566",
            email = "cobros@acme.co",
            bank_name = "Bancolombia",
            bank_account_type = "nomina",
            bank_account_number = "12345",
            declarations = "Declaro.",
        };

        var response = await MemberOf(tenantId, UserRole.Admin).PutAsJsonAsync(Route(tenantId), body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

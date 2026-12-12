using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Commands;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class TenantsControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private const string Route = "/api/admin/tenants";

    private readonly QuoteHubApiFactory _factory = factory;

    private static object Juridica(string documentNumber = "800197268", int verificationDigit = 4) => new
    {
        person_type = "juridica",
        display_name = "Acme",
        legal_name = "Acme S.A.S.",
        document_type = "NIT",
        document_number = documentNumber,
        verification_digit = verificationDigit,
        ruts = new[] { "8001972684", "900123456" },
        require_approval_for_pdf = true,
        admin = new { document_number = "79111222", full_name = "Carlos Gómez", email = "carlos@acme.co", temporary_password = "Temporal123*" },
    };

    [Fact]
    public async Task Post_WithoutToken_Returns401()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync(Route, Juridica());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("supervisor")]
    [InlineData("vendedor")]
    public async Task Post_WithTenantRole_Returns403(string role)
    {
        var response = await _factory.CreateClientWithRoles(role).PostAsJsonAsync(Route, Juridica());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Post_AsSuperAdmin_Returns201WithSnakeCaseEnvelope()
    {
        var created = new CreateTenantResponseDto(Guid.CreateVersion7(), Guid.CreateVersion7(), AdminHasExistingAccount: true);
        _factory.CreateTenantHandler
            .Handle(Arg.Is<CreateTenantCommand>(c => c.Tenant.PersonType == PersonType.Juridica && c.Tenant.Admin.Email == "carlos@acme.co" && c.Tenant.Ruts!.SequenceEqual(new[] { "8001972684", "900123456" })), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateTenantResponseDto>.Success(created, Message.TenantCreated));

        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, Juridica());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.TenantCreated, body.GetProperty("message").GetString());
        Assert.Equal(created.TenantId, body.GetProperty("results").GetProperty("tenant_id").GetGuid());
        Assert.Equal(created.AdminUserId, body.GetProperty("results").GetProperty("admin_user_id").GetGuid());
        Assert.True(body.GetProperty("results").GetProperty("admin_has_existing_account").GetBoolean());
    }

    [Fact]
    public async Task Post_InvalidPayload_Returns400WithSnakeCaseFieldsAndNeverReachesHandler()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, new
        {
            person_type = "natural",
            display_name = "",
            document_type = "CC",
            document_number = "abc",
            admin = new { email = "nope", temporary_password = "x" },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        var errors = problem.GetProperty("errors");
        Assert.True(errors.TryGetProperty("display_name", out _));
        Assert.True(errors.TryGetProperty("admin.email", out _));
        await _factory.CreateTenantHandler.DidNotReceive().Handle(
            Arg.Is<CreateTenantCommand>(c => c.Tenant.DocumentNumber == "abc"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Post_MissingRequiredField_Returns400ValidationProblem()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, new
        {
            person_type = "natural",
            document_type = "CC",
            document_number = "1020304050",
            admin = new { email = "ana@correo.co", temporary_password = "Temporal123*" },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.ValidationFailed, problem.GetProperty("title").GetString());
        Assert.True(problem.GetProperty("errors").TryGetProperty("body", out _));
    }

    [Fact]
    public async Task Post_MissingNestedRequiredField_PointsAtTheObjectWithoutLeakingTypes()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, new
        {
            person_type = "natural",
            display_name = "Ana",
            document_type = "CC",
            document_number = "1020304050",
            admin = new { temporary_password = "Temporal123*" },
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"admin\"", body);
        Assert.DoesNotContain("QuoteHub.", body);
    }

    [Fact]
    public async Task Post_UnknownEnumValue_Returns400()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, new { person_type = "empresa" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.True(problem.GetProperty("errors").TryGetProperty("person_type", out _));
        Assert.DoesNotContain("QuoteHub.", problem.ToString());
    }

    [Fact]
    public async Task Post_HandlerThrowsConflict_Returns409WithCodeAndMessage()
    {
        _factory.CreateTenantHandler
            .Handle(Arg.Is<CreateTenantCommand>(c => c.Tenant.DocumentNumber == "860002964"), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.TenantDocumentAlreadyRegistered, Message.TenantDocumentAlreadyRegistered));

        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, Juridica("860002964"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.TenantDocumentAlreadyRegistered, problem.GetProperty("code").GetString());
        Assert.Equal(Message.TenantDocumentAlreadyRegistered, problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Post_WrongVerificationDigit_Returns400OnThatFieldWithoutCallingHandler()
    {
        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, Juridica("890903938", 5));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(
            Message.TenantVerificationDigitInvalid,
            problem.GetProperty("errors").GetProperty("verification_digit")[0].GetString());
        await _factory.CreateTenantHandler.DidNotReceive()
            .Handle(Arg.Is<CreateTenantCommand>(c => c.Tenant.DocumentNumber == "890903938"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Post_UnexpectedFailure_Returns500WithoutInternalDetails()
    {
        _factory.CreateTenantHandler
            .Handle(Arg.Is<CreateTenantCommand>(c => c.Tenant.DocumentNumber == "899999068"), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("connection string Password=secret"));

        var response = await _factory.CreateClientWithRoles("super_admin").PostAsJsonAsync(Route, Juridica("899999068", 1));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("secret", body);
        Assert.Contains("correlation_id", body);
    }
}

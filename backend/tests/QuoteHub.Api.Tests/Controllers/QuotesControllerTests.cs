using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using QuoteHub.Api.Controllers;
using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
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
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Api.Tests.Controllers;

public class QuotesControllerTests(QuoteHubApiFactory factory) : IClassFixture<QuoteHubApiFactory>
{
    private static readonly DateTimeOffset _createdAt = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    private readonly QuoteHubApiFactory _factory = factory;

    private static string Route(Guid tenantId) => $"/api/tenants/{tenantId}/quotes";

    private static string Route(Guid tenantId, Guid quoteId) => $"{Route(tenantId)}/{quoteId}";

    private static object NewQuote(decimal amount = 2_500_000m) => new
    {
        client_id = Guid.CreateVersion7(),
        quote_reason_id = Guid.CreateVersion7(),
        issue_city = "Bogotá",
        issue_date = "2026-12-12",
        amount,
        description = "Honorarios de noviembre.",
        period_start = "2026-11-01",
        period_end = "2026-11-30",
        withholding_option = "without_deductions",
    };

    private static object Changes(int version = 3) => new
    {
        client_id = Guid.CreateVersion7(),
        quote_reason_id = Guid.CreateVersion7(),
        issue_city = "Medellín",
        issue_date = "2026-12-12",
        amount = 1_500_000.50m,
        description = "Honorarios ajustados.",
        withholding_option = "with_deductions",
        version,
    };

    private static object StatusChange(string status = "in_review", int version = 1) => new { status, version, note = "Lista para revisión." };

    public static TheoryData<string, string> Endpoints() => new()
    {
        { "POST", "" },
        { "GET", "" },
        { "GET", "/{id}" },
        { "PUT", "/{id}" },
        { "POST", "/{id}/status" },
    };

    public static TheoryData<UserRole> TenantRoles() => new() { UserRole.Admin, UserRole.Supervisor, UserRole.Vendedor };

    private static HttpRequestMessage Request(string method, string path, Guid tenantId) =>
        new(new HttpMethod(method), Route(tenantId) + path.Replace("{id}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal))
        {
            Content = (method, path) switch
            {
                ("POST", "") => JsonContent.Create(NewQuote()),
                ("PUT", _) => JsonContent.Create(Changes()),
                ("POST", _) => JsonContent.Create(StatusChange()),
                _ => null,
            },
        };

    private HttpClient MemberOf(Guid tenantId, string subject, UserRole role = UserRole.Vendedor)
    {
        _factory.TenantUserRepository.FindActiveRoleAsync(tenantId, subject, Arg.Any<CancellationToken>()).Returns(role);
        return _factory.CreateClientFor(subject, role.ToString().ToLowerInvariant());
    }

    private HttpClient MemberOf(Guid tenantId, UserRole role = UserRole.Vendedor) => MemberOf(tenantId, $"kc-{Guid.NewGuid()}", role);

    private static QuoteDetailDto Detail(Guid tenantId, Guid quoteId) => new()
    {
        Id = quoteId,
        TenantId = tenantId,
        Number = 12,
        Version = 4,
        Status = QuoteStatus.PartiallyPaid,
        Client = new QuoteClientDto
        {
            Id = Guid.CreateVersion7(),
            Name = "Acme S.A.S.",
            DocumentType = DocumentType.NIT,
            DocumentNumber = "900123456",
            VerificationDigit = 8,
            City = "Bogotá",
            IsActive = true,
        },
        QuoteReason = new QuoteReasonRefDto { Id = Guid.CreateVersion7(), Name = "Soporte", Abbreviation = "SO", IsActive = true },
        IssueCity = "Bogotá",
        IssueDate = new DateOnly(2026, 12, 12),
        Amount = 2_500_000m,
        AmountInWords = "DOS MILLONES QUINIENTOS MIL PESOS M/CTE",
        Description = "Honorarios de noviembre.",
        WithholdingOption = WithholdingOption.WithDeductions,
        PaidAmount = 1_000_000m,
        Balance = 1_500_000m,
        Payments = [],
        StatusHistory =
        [
            new QuoteStatusChangeDto { ToStatus = QuoteStatus.Created, ChangedBy = "Carlos Gómez", ChangedAt = _createdAt },
            new QuoteStatusChangeDto
            {
                FromStatus = QuoteStatus.Created, ToStatus = QuoteStatus.InReview, ChangedBy = "Carlos Gómez", ChangedAt = _createdAt,
            },
        ],
        AllowedTransitions = [QuoteStatus.Cancelled],
        CanEdit = false,
        CanApprove = false,
        CanPreview = false,
        CanDownload = true,
        CanRegisterPayment = true,
        CreatedAt = _createdAt,
        UpdatedAt = _createdAt,
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_WithoutToken_Returns401(string method, string path)
    {
        var response = await _factory.CreateClient().SendAsync(Request(method, path, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AnyEndpoint_MemberOfAnotherTenant_Returns403(string method, string path)
    {
        var response = await MemberOf(Guid.CreateVersion7(), UserRole.Admin).SendAsync(Request(method, path, Guid.CreateVersion7()));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(TenantRoles))]
    public async Task Create_AnyRoleOfTheTenant_Returns201AndSendsIdentityAndIdempotencyKey(UserRole role)
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        var idempotencyKey = Guid.NewGuid();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.CreateQuoteHandler.Handle(Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateQuoteResponseDto>.Success(new CreateQuoteResponseDto(quoteId, 12), Message.QuoteCreated));
        var request = new HttpRequestMessage(HttpMethod.Post, Route(tenantId)) { Content = JsonContent.Create(NewQuote()) };
        request.Headers.Add(QuotesController.IdempotencyKeyHeader, idempotencyKey.ToString());

        var response = await MemberOf(tenantId, subject, role).SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal(quoteId, results.GetProperty("quote_id").GetGuid());
        Assert.Equal(12, results.GetProperty("number").GetInt32());
        await _factory.CreateQuoteHandler.Received(1).Handle(
            Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId
                && c.IdentityId == subject
                && c.IdempotencyKey == idempotencyKey
                && c.Quote.Amount == 2_500_000m
                && c.Quote.IssueDate == new DateOnly(2026, 12, 12)
                && c.Quote.PeriodStart == new DateOnly(2026, 11, 1)
                && c.Quote.WithholdingOption == WithholdingOption.WithoutDeductions),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_WithoutIdempotencyKey_SendsNullKey()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.CreateQuoteHandler.Handle(Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<CreateQuoteResponseDto>.Success(new CreateQuoteResponseDto(Guid.CreateVersion7(), 1), Message.QuoteCreated));

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewQuote());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await _factory.CreateQuoteHandler.Received(1).Handle(
            Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId && c.IdempotencyKey == null), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10.555)]
    public async Task Create_InvalidAmount_Returns400OnAmount(decimal amount)
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewQuote(amount));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.ValidationFailed, problem.GetProperty("code").GetString());
        Assert.Equal(Message.QuoteAmountInvalid, problem.GetProperty("errors").GetProperty("amount")[0].GetString());
        await _factory.CreateQuoteHandler.DidNotReceive().Handle(
            Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_NumericWithholdingOption_Returns400()
    {
        var tenantId = Guid.CreateVersion7();
        var body = new
        {
            client_id = Guid.CreateVersion7(),
            quote_reason_id = Guid.CreateVersion7(),
            issue_city = "Bogotá",
            issue_date = "2026-12-12",
            amount = 100m,
            description = "Honorarios.",
            withholding_option = 1,
        };

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutBillingProfile_Returns409WithCode()
    {
        var tenantId = Guid.CreateVersion7();
        _factory.CreateQuoteHandler.Handle(Arg.Is<CreateQuoteCommand>(c => c.TenantId == tenantId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.QuoteBillingProfileMissing, Message.QuoteBillingProfileMissing));

        var response = await MemberOf(tenantId).PostAsJsonAsync(Route(tenantId), NewQuote());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.QuoteBillingProfileMissing, problem.GetProperty("code").GetString());
        Assert.Equal(Message.QuoteBillingProfileMissing, problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task List_WithFilters_Returns200WithSnakeCaseStatus()
    {
        var tenantId = Guid.CreateVersion7();
        var clientId = Guid.CreateVersion7();
        var summary = new QuoteSummaryDto
        {
            Id = Guid.CreateVersion7(),
            Number = 12,
            ClientId = clientId,
            ClientName = "Acme S.A.S.",
            QuoteReasonName = "Soporte",
            QuoteReasonAbbreviation = "SO",
            IssueDate = new DateOnly(2026, 12, 12),
            Amount = 2_500_000m,
            PaidAmount = 0m,
            Balance = 2_500_000m,
            Status = QuoteStatus.PendingPayment,
            CreatedAt = _createdAt,
        };
        _factory.ListQuotesHandler.Handle(Arg.Is<ListQuotesQuery>(q => q.TenantId == tenantId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<PagedResultDto<QuoteSummaryDto>>.Success(
                new PagedResultDto<QuoteSummaryDto>([summary], 1, 20, 1, 1), Message.QuotesListed));

        var response = await MemberOf(tenantId).GetAsync(
            $"{Route(tenantId)}?search=acme&status=pending_payment&client_id={clientId}&sort_by=issue_date&sort_order=asc");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("items")[0];
        Assert.Equal("pending_payment", item.GetProperty("status").GetString());
        Assert.Equal("2026-12-12", item.GetProperty("issue_date").GetString());
        Assert.Equal("SO", item.GetProperty("quote_reason_abbreviation").GetString());
        await _factory.ListQuotesHandler.Received(1).Handle(
            Arg.Is<ListQuotesQuery>(q => q.TenantId == tenantId
                && q.Filter.Search == "acme"
                && q.Filter.Status == "pending_payment"
                && q.Filter.ClientId == clientId
                && q.Filter.SortBy == "issue_date"
                && q.Filter.SortOrder == "asc"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task List_UnknownStatus_Returns400OnStatus()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).GetAsync($"{Route(tenantId)}?status=archived");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.QuoteStatusFilterInvalid, problem.GetProperty("errors").GetProperty("status")[0].GetString());
    }

    [Fact]
    public async Task Get_QuoteOfTheTenant_SendsIdentityAndReturnsSnakeCaseEnums()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.GetQuoteHandler.Handle(
                Arg.Is<GetQuoteQuery>(q => q.TenantId == tenantId && q.QuoteId == quoteId && q.IdentityId == subject), Arg.Any<CancellationToken>())
            .Returns(ResultDto<QuoteDetailDto>.Success(Detail(tenantId, quoteId), Message.QuoteRetrieved));

        var response = await MemberOf(tenantId, subject).GetAsync(Route(tenantId, quoteId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("partially_paid", results.GetProperty("status").GetString());
        Assert.Equal("with_deductions", results.GetProperty("withholding_option").GetString());
        Assert.Equal("nit", results.GetProperty("client").GetProperty("document_type").GetString());
        Assert.Equal("cancelled", results.GetProperty("allowed_transitions")[0].GetString());
        Assert.Equal("in_review", results.GetProperty("status_history")[1].GetProperty("to_status").GetString());
        Assert.Equal(JsonValueKind.Null, results.GetProperty("status_history")[0].GetProperty("from_status").ValueKind);
        Assert.Equal(4, results.GetProperty("version").GetInt32());
        Assert.True(results.GetProperty("can_register_payment").GetBoolean());
        Assert.Equal(1_500_000m, results.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task Get_UnknownQuote_Returns404()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        _factory.GetQuoteHandler.Handle(Arg.Is<GetQuoteQuery>(q => q.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException(ErrorCode.QuoteNotFound, Message.QuoteNotFound));

        var response = await MemberOf(tenantId).GetAsync(Route(tenantId, quoteId));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(ErrorCode.QuoteNotFound, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Update_ValidChanges_SendsThemWithVersionAndIdentity()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.UpdateQuoteHandler.Handle(Arg.Is<UpdateQuoteCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<UpdateQuoteResponseDto>.Success(new UpdateQuoteResponseDto(quoteId), Message.QuoteUpdated));

        var response = await MemberOf(tenantId, subject, UserRole.Supervisor).PutAsJsonAsync(Route(tenantId, quoteId), Changes(version: 3));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(quoteId, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results").GetProperty("quote_id").GetGuid());
        await _factory.UpdateQuoteHandler.Received(1).Handle(
            Arg.Is<UpdateQuoteCommand>(c => c.TenantId == tenantId
                && c.IdentityId == subject
                && c.Quote.Version == 3
                && c.Quote.Amount == 1_500_000.50m
                && c.Quote.WithholdingOption == WithholdingOption.WithDeductions),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_WithoutVersion_Returns400OnVersion()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PutAsJsonAsync(Route(tenantId, Guid.CreateVersion7()), Changes(version: 0));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.QuoteVersionRequired, problem.GetProperty("errors").GetProperty("version")[0].GetString());
    }

    [Fact]
    public async Task Update_ModifiedByAnotherPerson_Returns409ConcurrencyConflict()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        _factory.UpdateQuoteHandler.Handle(Arg.Is<UpdateQuoteCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.QuoteConcurrencyConflict, Message.QuoteConcurrencyConflict));

        var response = await MemberOf(tenantId).PutAsJsonAsync(Route(tenantId, quoteId), Changes());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.QuoteConcurrencyConflict, problem.GetProperty("code").GetString());
        Assert.Equal(Message.QuoteConcurrencyConflict, problem.GetProperty("title").GetString());
        Assert.Equal(409, problem.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task ChangeStatus_SnakeCaseStatus_SendsItWithIdentity()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.ChangeQuoteStatusHandler.Handle(Arg.Is<ChangeQuoteStatusCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<ChangeQuoteStatusResponseDto>.Success(
                new ChangeQuoteStatusResponseDto(quoteId, QuoteStatus.InReview), Message.QuoteStatusChanged));

        var response = await MemberOf(tenantId, subject).PostAsJsonAsync($"{Route(tenantId, quoteId)}/status", StatusChange("in_review", 2));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var results = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("results");
        Assert.Equal("in_review", results.GetProperty("status").GetString());
        await _factory.ChangeQuoteStatusHandler.Received(1).Handle(
            Arg.Is<ChangeQuoteStatusCommand>(c => c.TenantId == tenantId
                && c.IdentityId == subject
                && c.Change.Status == QuoteStatus.InReview
                && c.Change.Version == 2
                && c.Change.Note == "Lista para revisión."),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeStatus_UnknownStatus_Returns400()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync($"{Route(tenantId, Guid.CreateVersion7())}/status", StatusChange("archived"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ChangeStatus_WithoutVersion_Returns400OnVersion()
    {
        var tenantId = Guid.CreateVersion7();

        var response = await MemberOf(tenantId).PostAsJsonAsync($"{Route(tenantId, Guid.CreateVersion7())}/status", StatusChange(version: 0));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(Message.QuoteVersionRequired, problem.GetProperty("errors").GetProperty("version")[0].GetString());
    }

    [Fact]
    public async Task ChangeStatus_TransitionNotAllowed_Returns409WithCode()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        _factory.ChangeQuoteStatusHandler.Handle(Arg.Is<ChangeQuoteStatusCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ConflictException(ErrorCode.QuoteTransitionNotAllowed, Message.QuoteTransitionNotAllowed));

        var response = await MemberOf(tenantId).PostAsJsonAsync($"{Route(tenantId, quoteId)}/status", StatusChange("paid"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(ErrorCode.QuoteTransitionNotAllowed, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ChangeStatus_HandlerForbids_Returns403ProblemWithCode()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        _factory.ChangeQuoteStatusHandler.Handle(Arg.Is<ChangeQuoteStatusCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .ThrowsAsync(new ForbiddenException(ErrorCode.QuoteApprovalRequired, Message.QuoteApprovalRequired));

        var response = await MemberOf(tenantId).PostAsJsonAsync($"{Route(tenantId, quoteId)}/status", StatusChange());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(ErrorCode.QuoteApprovalRequired, problem.GetProperty("code").GetString());
        Assert.Equal(Message.QuoteApprovalRequired, problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task RegisterPayment_MultipartOnSpanishCultureServer_BindsDecimalAndEveryAttachment()
    {
        var tenantId = Guid.CreateVersion7();
        var quoteId = Guid.CreateVersion7();
        var paymentId = Guid.CreateVersion7();
        var subject = $"kc-{Guid.NewGuid()}";
        _factory.RegisterPaymentHandler.Handle(Arg.Is<RegisterPaymentCommand>(c => c.QuoteId == quoteId), Arg.Any<CancellationToken>())
            .Returns(ResultDto<RegisterPaymentResponseDto>.Success(
                new RegisterPaymentResponseDto(quoteId, paymentId, QuoteStatus.PartiallyPaid), Message.QuotePaymentRegistered));
        var png = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        png.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        var pdf = new ByteArrayContent([0x25, 0x50, 0x44, 0x46]);
        pdf.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        var form = new MultipartFormDataContent
        {
            { new StringContent("1500000.50"), "amount" },
            { new StringContent("2026-12-10"), "paid_on" },
            { new StringContent("Transferencia"), "note" },
            { new StringContent("4"), "version" },
            { png, "attachments", "soporte.png" },
            { pdf, "attachments", "extracto.pdf" },
        };
        var originalCulture = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-CO");

        try
        {
            var response = await MemberOf(tenantId, subject, UserRole.Vendedor).PostAsync($"{Route(tenantId, quoteId)}/payments", form);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
        finally
        {
            CultureInfo.DefaultThreadCurrentCulture = originalCulture;
        }

        await _factory.RegisterPaymentHandler.Received(1).Handle(
            Arg.Is<RegisterPaymentCommand>(c => c.IdentityId == subject
                && c.Payment.Amount == 1_500_000.50m
                && c.Payment.PaidOn == new DateOnly(2026, 12, 10)
                && c.Payment.Version == 4
                && c.Payment.Attachments.Count == 2
                && c.Payment.Attachments[0].FileName == "soporte.png"
                && c.Payment.Attachments[0].ContentType == "image/png"
                && c.Payment.Attachments[1].ContentType == "application/pdf"
                && c.Payment.Attachments[1].Content.Length == 4),
            Arg.Any<CancellationToken>());
    }
}

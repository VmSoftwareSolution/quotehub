using QuoteHub.Application.Features.Quotes.Shared.Mappers;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.Quotes;

internal static class QuoteEntities
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static readonly DateTimeOffset Now = new(2026, 12, 12, 15, 30, 0, TimeSpan.Zero);

    public static readonly Guid TenantId = Guid.CreateVersion7(CreatedAt);

    public const string IdentityId = "kc-vendedor";

    public static QuoteEntity Created(decimal amount = 1_500_000m)
    {
        var id = Guid.CreateVersion7(CreatedAt);
        var actor = Seller();

        return new QuoteEntity
        {
            Id = id,
            TenantId = TenantId,
            Number = 7,
            ClientId = Guid.CreateVersion7(CreatedAt),
            QuoteReasonId = Guid.CreateVersion7(CreatedAt),
            IssueCity = "Cali",
            IssueDate = new DateOnly(2026, 12, 1),
            Amount = amount,
            Description = "Mantenimiento de redes eléctricas.",
            PeriodStart = new DateOnly(2026, 11, 1),
            PeriodEnd = new DateOnly(2026, 11, 30),
            ContractReference = "OS-045",
            WithholdingOption = WithholdingOption.WithoutDeductions,
            Status = QuoteStatus.Created,
            Version = 1,
            Payments = [],
            StatusChanges =
            [
                new QuoteStatusChangeEntity
                {
                    Id = Guid.CreateVersion7(CreatedAt),
                    QuoteId = id,
                    ToStatus = QuoteStatus.Created,
                    ChangedByUserId = actor.Id,
                    ChangedBy = actor.FullName,
                    ChangedAt = CreatedAt,
                },
            ],
            CreatedAt = CreatedAt,
            UpdatedAt = CreatedAt,
        };
    }

    public static QuoteEntity In(QuoteStatus status, decimal amount = 1_500_000m)
    {
        var quote = Created(amount);
        quote.Status = status;
        quote.Version = 4;
        return quote;
    }

    public static QuoteEntity WithPayment(QuoteStatus status, decimal paid, decimal amount = 1_500_000m)
    {
        var quote = In(status, amount);
        quote.Payments.Add(Payment(quote, paid, Guid.CreateVersion7(CreatedAt)));
        return quote;
    }

    public static QuotePaymentEntity Payment(QuoteEntity quote, decimal amount, Guid? idempotencyKey = null) => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        QuoteId = quote.Id,
        Amount = amount,
        PaidOn = new DateOnly(2026, 12, 5),
        RegisteredByUserId = Seller().Id,
        RegisteredBy = Seller().FullName,
        IdempotencyKey = idempotencyKey,
        CreatedAt = CreatedAt,
    };

    public static TenantUserEntity Seller(UserRole role = UserRole.Vendedor) => new()
    {
        Id = Guid.Parse("01938a00-0000-7000-8000-000000000001"),
        TenantId = TenantId,
        IdentityId = IdentityId,
        DocumentNumber = "1020304050",
        FullName = "Laura Díaz",
        Email = "laura@acme.co",
        Role = role,
        MustChangePassword = false,
        IsActive = true,
        CreatedAt = CreatedAt,
    };

    public static TenantEntity Tenant(bool requireApprovalForPdf = false) => new()
    {
        Id = TenantId,
        PersonType = PersonType.Natural,
        DisplayName = "Victor Mosquera",
        DocumentType = DocumentType.CC,
        DocumentNumber = "94382485",
        Ruts = [],
        RequireApprovalForPdf = requireApprovalForPdf,
        IsActive = true,
        CreatedAt = CreatedAt,
    };

    public static TenantBillingProfileEntity Profile() => new()
    {
        TenantId = TenantId,
        DocumentIssuePlace = "Cali, Valle del Cauca",
        EconomicActivities = "4321 / 4330 / 9511",
        TaxRegime = "Persona Natural — No Responsable de IVA",
        Address = "Carrera 24 # 28 - 83",
        City = "Cali",
        Phone = "3000000000",
        Email = "victor@test.co",
        BankName = "Bancolombia",
        BankAccountType = BankAccountType.Ahorros,
        BankAccountNumber = "123456789",
        Declarations = "Primera declaración.\n\nSegunda declaración.",
        UpdatedAt = CreatedAt,
    };

    public static ClientEntity Client(QuoteEntity quote, bool isActive = true) => new()
    {
        Id = quote.ClientId,
        TenantId = TenantId,
        Name = "Constructora Andina S.A.S.",
        DocumentType = DocumentType.NIT,
        DocumentNumber = "900123456",
        VerificationDigit = 8,
        Address = "Calle 10 # 5-20",
        City = "Cali",
        ContactName = "Tesorería",
        IsActive = isActive,
        CreatedAt = CreatedAt,
    };

    public static QuoteReasonEntity Reason(QuoteEntity quote, bool isActive = true) => new()
    {
        Id = quote.QuoteReasonId,
        TenantId = TenantId,
        Name = "Soporte",
        Abbreviation = "SO",
        Description = "Soporte técnico.",
        IsActive = isActive,
        CreatedAt = CreatedAt,
    };

    public static decimal Balance(QuoteEntity quote) => quote.Balance();
}

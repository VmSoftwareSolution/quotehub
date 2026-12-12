using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Infrastructure.Pdf;

namespace QuoteHub.Infrastructure.Tests.Pdf;

public class QuotePdfRendererTests
{
    private static readonly byte[] _pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] _pdfSignature = "%PDF"u8.ToArray();

    private readonly QuotePdfRenderer _renderer;

    public QuotePdfRendererTests()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        _renderer = new QuotePdfRenderer();
    }

    private static QuotePdfContent Content() => new()
    {
        IsDraft = true,
        IsNaturalPerson = true,
        Number = "007",
        IssueCity = "Cali",
        IssueDate = new DateOnly(2026, 12, 12),
        Issuer = new QuotePdfParty("Victor Mosquera", "C.C. 94.382.485", null),
        Client = new QuotePdfParty("Constructora Andina S.A.S.", "NIT 900.123.456-8", "Calle 10 # 5 - 20, Cali"),
        Profile = new TenantBillingProfileEntity
        {
            TenantId = Guid.NewGuid(),
            EconomicActivities = "4321",
            TaxRegime = "No responsable de IVA",
            Address = "Carrera 24 # 28 - 83",
            City = "Cali",
            Phone = "3000000000",
            Email = "victor@test.co",
            BankName = "Bancolombia",
            BankAccountType = BankAccountType.Ahorros,
            BankAccountNumber = "123456789",
            Declarations = "Declaro que la información es veraz.",
            UpdatedAt = DateTimeOffset.UnixEpoch,
        },
        Amount = 1_500_000m,
        AmountInWords = "UN MILLÓN QUINIENTOS MIL PESOS MONEDA CORRIENTE (M/CTE.)",
        Description = "Instalaciones eléctricas.",
    };

    [Fact]
    public void RenderPages_ReturnsOnePngImagePerPage()
    {
        var pages = _renderer.RenderPages(Content());

        Assert.NotEmpty(pages);
        Assert.All(pages, page => Assert.Equal(_pngSignature, page[.._pngSignature.Length]));
    }

    [Fact]
    public void Render_ReturnsPdfDocument()
    {
        var pdf = _renderer.Render(Content() with { IsDraft = false });

        Assert.Equal(_pdfSignature, pdf[.._pdfSignature.Length]);
    }
}

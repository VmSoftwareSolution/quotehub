using QuoteHub.Application.Common.Formatting;
using QuoteHub.Application.Common.Storage;
using QuoteHub.Application.Features.Quotes.Shared.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Features.Quotes.Shared.Mappers;

public static class QuotePdfContentMapper
{
    public const string PdfContentType = "application/pdf";

    public static QuotePdfContent ToPdfContent(
        this QuoteEntity quote, TenantEntity tenant, TenantBillingProfileEntity profile, ClientEntity client, bool isDraft) => new()
    {
        IsDraft = isDraft,
        IsNaturalPerson = tenant.PersonType == PersonType.Natural,
        Number = QuoteNumberFormat.ToDisplay(quote.Number),
        IssueCity = quote.IssueCity,
        IssueDate = quote.IssueDate,
        Issuer = new QuotePdfParty(
            tenant.LegalName ?? tenant.DisplayName,
            IssuerDocument(tenant, profile),
            $"{profile.Address}, {profile.City}"),
        Client = new QuotePdfParty(
            client.Name,
            FormatDocument(client.DocumentType, client.DocumentNumber, client.VerificationDigit),
            $"{client.Address}, {client.City}"),
        ClientContact = ClientContact(client),
        Profile = profile,
        Amount = quote.Amount,
        AmountInWords = AmountInWords.ToPesos(quote.Amount),
        Description = quote.Description,
        PeriodStart = quote.PeriodStart,
        PeriodEnd = quote.PeriodEnd,
        ContractReference = quote.ContractReference,
        WithholdingOption = quote.WithholdingOption,
    };

    public static QuoteFileDto ToFile(this QuoteDocumentEntity document, byte[] content) => new(document.FileName, document.ContentType, content);

    public static QuoteDocumentEntity ToDocumentEntity(this QuoteEntity quote, byte[] content, DateTimeOffset now)
    {
        var fileName = QuoteNumberFormat.ToFileName(quote.Number);

        return new QuoteDocumentEntity
        {
            QuoteId = quote.Id,
            FileName = fileName,
            StorageKey = StorageKeys.QuoteDocument(quote.TenantId, quote.Id, fileName),
            ContentType = PdfContentType,
            SizeBytes = content.LongLength,
            CreatedAt = now,
        };
    }

    private static string IssuerDocument(TenantEntity tenant, TenantBillingProfileEntity profile)
    {
        var document = FormatDocument(tenant.DocumentType, tenant.DocumentNumber, tenant.VerificationDigit);
        return profile.DocumentIssuePlace is { } place ? $"{document} expedida en {place}" : document;
    }

    private static string FormatDocument(DocumentType documentType, string number, int? verificationDigit) =>
        verificationDigit is { } digit ? $"{documentType} {number}-{digit}" : $"{documentType} {number}";

    private static string? ClientContact(ClientEntity client)
    {
        var parts = new[] { client.ContactName, client.ContactEmail, client.ContactPhone }.Where(p => p is not null).ToList();
        return parts.Count == 0 ? null : string.Join(" — ", parts);
    }
}

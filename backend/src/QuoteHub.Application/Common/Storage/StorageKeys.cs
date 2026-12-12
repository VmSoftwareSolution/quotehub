namespace QuoteHub.Application.Common.Storage;

public static class StorageKeys
{
    public static string QuoteDocument(Guid tenantId, Guid quoteId, string fileName) =>
        $"tenants/{tenantId}/quotes/{quoteId}/{fileName}";

    public static string PaymentAttachment(Guid tenantId, Guid quoteId, Guid paymentId, Guid attachmentId, string extension) =>
        $"tenants/{tenantId}/quotes/{quoteId}/payments/{paymentId}/{attachmentId}{extension}";
}

using QuoteHub.Domain.Entities;

namespace QuoteHub.Application.Tests.Features.QuoteReasons;

internal static class QuoteReasonEntities
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static readonly Guid TenantId = Guid.CreateVersion7(CreatedAt);

    public static QuoteReasonEntity Repuestos() => new()
    {
        Id = Guid.CreateVersion7(CreatedAt),
        TenantId = TenantId,
        Name = "Repuestos",
        Abbreviation = "RE",
        Description = "Venta de repuestos para equipos del cliente.",
        IsActive = true,
        CreatedAt = CreatedAt,
    };
}

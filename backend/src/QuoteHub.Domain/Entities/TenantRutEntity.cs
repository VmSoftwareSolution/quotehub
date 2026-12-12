namespace QuoteHub.Domain.Entities;

public sealed class TenantRutEntity
{
    public required Guid Id { get; set; }

    public required Guid TenantId { get; set; }

    public required string Rut { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}

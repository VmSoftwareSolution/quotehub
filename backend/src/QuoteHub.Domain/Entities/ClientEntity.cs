using QuoteHub.Domain.Enums;

namespace QuoteHub.Domain.Entities;

public sealed class ClientEntity
{
    public required Guid Id { get; set; }

    public required Guid TenantId { get; set; }

    public required string Name { get; set; }

    public required DocumentType DocumentType { get; set; }

    public required string DocumentNumber { get; set; }

    public int? VerificationDigit { get; set; }

    public required string Address { get; set; }

    public required string City { get; set; }

    public string? ContactName { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactPhone { get; set; }

    public required bool IsActive { get; set; }

    public required DateTimeOffset CreatedAt { get; set; }
}

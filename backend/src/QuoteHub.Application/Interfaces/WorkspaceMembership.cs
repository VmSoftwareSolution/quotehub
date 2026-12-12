using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Interfaces;

public sealed record WorkspaceMembership(Guid TenantId, string DisplayName, string? LegalName, UserRole Role);

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;

public sealed record InitialAdminDto
{
    public string? DocumentNumber { get; init; }

    public string? FullName { get; init; }

    public required string Email { get; init; }

    public required string TemporaryPassword { get; init; }
}

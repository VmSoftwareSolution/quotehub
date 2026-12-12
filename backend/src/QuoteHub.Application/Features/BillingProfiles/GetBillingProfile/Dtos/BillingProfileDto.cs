namespace QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;

public sealed record BillingProfileDto
{
    public required BillingIssuerDto Issuer { get; init; }

    public BillingProfileDetailDto? Profile { get; init; }
}

namespace QuoteHub.Application.Interfaces;

public sealed record ProvisionedIdentity(string IdentityId, bool IsNew, bool WasDisabled);

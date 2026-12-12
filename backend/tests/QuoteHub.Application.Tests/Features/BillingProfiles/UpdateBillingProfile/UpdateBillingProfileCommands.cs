using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Dtos;
using QuoteHub.Domain.Enums;

namespace QuoteHub.Application.Tests.Features.BillingProfiles.UpdateBillingProfile;

internal static class UpdateBillingProfileCommands
{
    public static readonly Guid TenantId = Guid.CreateVersion7(BillingProfileEntities.UpdatedAt);

    public static UpdateBillingProfileCommand Complete() => new(TenantId, new UpdateBillingProfileRequestDto
    {
        DocumentIssuePlace = "   ",
        EconomicActivities = " 6201, 7020 ",
        TaxRegime = " No responsable de IVA ",
        Address = " Carrera 15 # 93-60 ",
        City = " Bogotá ",
        Phone = " 3104445566 ",
        Email = " Cobros@Acme.CO ",
        BankName = " Bancolombia ",
        BankAccountType = BankAccountType.Corriente,
        BankAccountNumber = " 123-456789-01 ",
        Declarations = " No soy responsable de IVA.\n\nCotizo a seguridad social. ",
    });

    public static UpdateBillingProfileCommand With(Func<UpdateBillingProfileRequestDto, UpdateBillingProfileRequestDto> change)
    {
        var command = Complete();
        return command with { Profile = change(command.Profile) };
    }
}

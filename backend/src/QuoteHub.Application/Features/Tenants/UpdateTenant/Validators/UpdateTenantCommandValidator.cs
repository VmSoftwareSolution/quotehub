using FluentValidation;
using QuoteHub.Application.Features.Tenants.UpdateTenant.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.UpdateTenant.Validators;

public sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    private readonly ITenantRepository _tenantRepository;

    public UpdateTenantCommandValidator(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;

        RuleFor(x => x.Tenant.DisplayName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Tenant.LegalName).MaximumLength(200).CustomAsync(FitPersonTypeAsync);
        RuleFor(x => x.Tenant.Ruts).ValidRutList();
        RuleForEach(x => x.Tenant.Ruts).ValidRut();
    }

    private async Task FitPersonTypeAsync(string? legalName, ValidationContext<UpdateTenantCommand> context, CancellationToken cancellationToken)
    {
        var personType = await _tenantRepository.FindPersonTypeAsync(context.InstanceToValidate.TenantId, cancellationToken);
        var hasLegalName = !string.IsNullOrWhiteSpace(legalName);

        if (personType == PersonType.Juridica && !hasLegalName)
        {
            context.AddFailure(Message.TenantLegalNameRequired);
        }

        if (personType == PersonType.Natural && hasLegalName)
        {
            context.AddFailure(Message.TenantLegalNameNotAllowed);
        }
    }
}

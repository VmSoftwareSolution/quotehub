using NSubstitute;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Dtos;
using QuoteHub.Application.Features.BillingProfiles.GetBillingProfile.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Tests.Features.Tenants;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.BillingProfiles.GetBillingProfile;

public class GetBillingProfileQueryHandlerTests
{
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly ITenantBillingProfileRepository _billingProfileRepository = Substitute.For<ITenantBillingProfileRepository>();
    private readonly TenantEntity _tenant = TenantEntities.Acme();
    private readonly GetBillingProfileQueryHandler _handler;

    public GetBillingProfileQueryHandlerTests()
    {
        _tenantRepository.FindByIdAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns(_tenant);
        _handler = new GetBillingProfileQueryHandler(_tenantRepository, _billingProfileRepository);
    }

    [Fact]
    public async Task Handle_TenantWithoutProfile_ReturnsIssuerAndNullProfile()
    {
        var result = await _handler.Handle(new GetBillingProfileQuery(_tenant.Id), CancellationToken.None);

        Assert.Equal(Message.BillingProfileRetrieved, result.Message);
        Assert.Null(result.Results.Profile);
        var issuer = result.Results.Issuer;
        Assert.Equal(PersonType.Juridica, issuer.PersonType);
        Assert.Equal("Acme", issuer.DisplayName);
        Assert.Equal("Acme S.A.S.", issuer.LegalName);
        Assert.Equal(DocumentType.NIT, issuer.DocumentType);
        Assert.Equal("800197268", issuer.DocumentNumber);
        Assert.Equal(4, issuer.VerificationDigit);
    }

    [Fact]
    public async Task Handle_TenantWithProfile_ReturnsItsDetail()
    {
        var profile = BillingProfileEntities.Existing(_tenant.Id);
        _billingProfileRepository.FindAsync(_tenant.Id, Arg.Any<CancellationToken>()).Returns(profile);

        var result = await _handler.Handle(new GetBillingProfileQuery(_tenant.Id), CancellationToken.None);

        var detail = Assert.IsType<BillingProfileDetailDto>(result.Results.Profile);
        Assert.Equal(profile.DocumentIssuePlace, detail.DocumentIssuePlace);
        Assert.Equal(profile.EconomicActivities, detail.EconomicActivities);
        Assert.Equal(profile.TaxRegime, detail.TaxRegime);
        Assert.Equal(profile.Address, detail.Address);
        Assert.Equal(profile.City, detail.City);
        Assert.Equal(profile.Phone, detail.Phone);
        Assert.Equal(profile.Email, detail.Email);
        Assert.Equal(profile.BankName, detail.BankName);
        Assert.Equal(BankAccountType.Ahorros, detail.BankAccountType);
        Assert.Equal(profile.BankAccountNumber, detail.BankAccountNumber);
        Assert.Equal(profile.Declarations, detail.Declarations);
        Assert.Equal(BillingProfileEntities.UpdatedAt, detail.UpdatedAt);
        Assert.Equal("800197268", result.Results.Issuer.DocumentNumber);
    }

    [Fact]
    public async Task Handle_UnknownTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetBillingProfileQuery(Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.BillingProfileTenantNotFound, exception.Code);
        await _billingProfileRepository.DidNotReceiveWithAnyArgs().FindAsync(default, default);
    }
}

using NSubstitute;
using QuoteHub.Application.Features.BillingProfiles.UpdateBillingProfile.Commands;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.BillingProfiles.UpdateBillingProfile;

public class UpdateBillingProfileCommandHandlerTests
{
    private readonly ITenantBillingProfileRepository _billingProfileRepository = Substitute.For<ITenantBillingProfileRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly UpdateBillingProfileCommandHandler _handler;

    public UpdateBillingProfileCommandHandlerTests()
    {
        _timeProvider.GetUtcNow().Returns(BillingProfileEntities.Now);
        _handler = new UpdateBillingProfileCommandHandler(_billingProfileRepository, _unitOfWork, _timeProvider);
    }

    [Fact]
    public async Task Handle_TenantWithoutProfile_CreatesItNormalized()
    {
        var result = await _handler.Handle(UpdateBillingProfileCommands.Complete(), CancellationToken.None);

        Assert.Equal(Message.BillingProfileSaved, result.Message);
        Assert.Equal(UpdateBillingProfileCommands.TenantId, result.Results.TenantId);
        _billingProfileRepository.Received(1).Add(Arg.Is<TenantBillingProfileEntity>(p =>
            p.TenantId == UpdateBillingProfileCommands.TenantId
            && p.DocumentIssuePlace == null
            && p.EconomicActivities == "6201, 7020"
            && p.TaxRegime == "No responsable de IVA"
            && p.Address == "Carrera 15 # 93-60"
            && p.City == "Bogotá"
            && p.Phone == "3104445566"
            && p.Email == "cobros@acme.co"
            && p.BankName == "Bancolombia"
            && p.BankAccountType == BankAccountType.Corriente
            && p.BankAccountNumber == "123-456789-01"
            && p.Declarations == "No soy responsable de IVA.\n\nCotizo a seguridad social."
            && p.UpdatedAt == BillingProfileEntities.Now));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ExistingProfile_UpdatesItInPlaceWithoutAdding()
    {
        var profile = BillingProfileEntities.Existing(UpdateBillingProfileCommands.TenantId);
        _billingProfileRepository.FindAsync(UpdateBillingProfileCommands.TenantId, Arg.Any<CancellationToken>()).Returns(profile);

        await _handler.Handle(UpdateBillingProfileCommands.Complete(), CancellationToken.None);

        _billingProfileRepository.DidNotReceiveWithAnyArgs().Add(default!);
        Assert.Equal(UpdateBillingProfileCommands.TenantId, profile.TenantId);
        Assert.Null(profile.DocumentIssuePlace);
        Assert.Equal("6201, 7020", profile.EconomicActivities);
        Assert.Equal("No responsable de IVA", profile.TaxRegime);
        Assert.Equal("Carrera 15 # 93-60", profile.Address);
        Assert.Equal("3104445566", profile.Phone);
        Assert.Equal("cobros@acme.co", profile.Email);
        Assert.Equal("Bancolombia", profile.BankName);
        Assert.Equal(BankAccountType.Corriente, profile.BankAccountType);
        Assert.Equal("123-456789-01", profile.BankAccountNumber);
        Assert.Equal("No soy responsable de IVA.\n\nCotizo a seguridad social.", profile.Declarations);
        Assert.Equal(BillingProfileEntities.Now, profile.UpdatedAt);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DocumentIssuePlaceWithText_KeepsItTrimmed()
    {
        await _handler.Handle(UpdateBillingProfileCommands.With(p => p with { DocumentIssuePlace = " Medellín " }), CancellationToken.None);

        _billingProfileRepository.Received(1).Add(Arg.Is<TenantBillingProfileEntity>(p => p.DocumentIssuePlace == "Medellín"));
    }
}

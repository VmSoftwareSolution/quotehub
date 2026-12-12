using NSubstitute;
using QuoteHub.Application.Features.Tenants.GetTenant.Queries;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Exceptions;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Tenants.GetTenant;

public class GetTenantQueryHandlerTests
{
    private readonly ITenantRepository _tenantRepository = Substitute.For<ITenantRepository>();
    private readonly GetTenantQueryHandler _handler;

    public GetTenantQueryHandlerTests()
    {
        _handler = new GetTenantQueryHandler(_tenantRepository);
    }

    [Fact]
    public async Task Handle_ExistingTenant_ReturnsDetailWithRutsInCreationOrder()
    {
        var tenant = TenantEntities.Acme();
        tenant.Ruts =
        [
            new TenantRutEntity { Id = Guid.CreateVersion7(), TenantId = tenant.Id, Rut = "900123456", CreatedAt = TenantEntities.CreatedAt.AddDays(1) },
            new TenantRutEntity { Id = Guid.CreateVersion7(), TenantId = tenant.Id, Rut = "8001972684", CreatedAt = TenantEntities.CreatedAt },
        ];
        _tenantRepository.FindByIdAsync(tenant.Id, Arg.Any<CancellationToken>()).Returns(tenant);

        var result = await _handler.Handle(new GetTenantQuery(tenant.Id), CancellationToken.None);

        Assert.Equal(Message.TenantRetrieved, result.Message);
        Assert.Equal(tenant.Id, result.Results.Id);
        Assert.Equal(PersonType.Juridica, result.Results.PersonType);
        Assert.Equal("Acme S.A.S.", result.Results.LegalName);
        Assert.Equal("800197268", result.Results.DocumentNumber);
        Assert.Equal(["8001972684", "900123456"], result.Results.Ruts);
        Assert.True(result.Results.IsActive);
    }

    [Fact]
    public async Task Handle_UnknownTenant_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(new GetTenantQuery(Guid.CreateVersion7()), CancellationToken.None));

        Assert.Equal(ErrorCode.TenantNotFound, exception.Code);
        Assert.Equal(Message.TenantNotFound, exception.Message);
    }
}

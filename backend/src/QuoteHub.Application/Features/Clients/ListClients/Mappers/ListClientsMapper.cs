using QuoteHub.Application.Common.Pagination;
using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.ListClients.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.ListClients.Mappers;

public static class ListClientsMapper
{
    public static ClientListCriteria ToCriteria(this ListClientsRequestDto dto, Guid tenantId)
    {
        var sortBy = SnakeCaseEnum.ParseOrNull<ClientSortField>(dto.SortBy) ?? ClientSortField.Name;

        return new ClientListCriteria
        {
            TenantId = tenantId,
            Page = dto.ToPageCriteria(),
            Search = NullIfBlank(dto.Search),
            IsActive = dto.IsActive,
            SortBy = sortBy,
            SortOrder = SnakeCaseEnum.ParseOrNull<SortDirection>(dto.SortOrder) ?? DefaultSortOrder(sortBy),
        };
    }

    public static ResultDto<PagedResultDto<ClientSummaryDto>> ToResult(this PagedEntities<ClientEntity> clients, ClientListCriteria criteria)
    {
        var page = PagedResultDto<ClientSummaryDto>.Create(clients.Items.Select(ToClientSummary).ToList(), criteria.Page, clients.TotalCount);

        return ResultDto<PagedResultDto<ClientSummaryDto>>.Success(page, Message.ClientsListed);
    }

    private static SortDirection DefaultSortOrder(ClientSortField sortBy) =>
        sortBy == ClientSortField.CreatedAt ? SortDirection.Desc : SortDirection.Asc;

    private static ClientSummaryDto ToClientSummary(ClientEntity client) => new()
    {
        Id = client.Id,
        Name = client.Name,
        DocumentType = client.DocumentType,
        DocumentNumber = client.DocumentNumber,
        VerificationDigit = client.VerificationDigit,
        City = client.City,
        ContactName = client.ContactName,
        IsActive = client.IsActive,
        CreatedAt = client.CreatedAt,
    };

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Clients.DeleteClient.Dtos;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Clients.DeleteClient.Mappers;

public static class DeleteClientMapper
{
    public static void MarkInactive(this ClientEntity client) => client.IsActive = false;

    public static ResultDto<DeleteClientResponseDto> ToResult(ClientEntity client) =>
        ResultDto<DeleteClientResponseDto>.Success(new DeleteClientResponseDto(client.Id), Message.ClientDeleted);
}

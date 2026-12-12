using QuoteHub.Application.Common.Responses;
using QuoteHub.Application.Features.Tenants.CreateTenant.Dtos;
using QuoteHub.Application.Interfaces;
using QuoteHub.Domain.Entities;
using QuoteHub.Domain.Enums;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Features.Tenants.CreateTenant.Mappers;

public static class CreateTenantMapper
{
    public static TenantEntity ToTenantEntity(this CreateTenantRequestDto dto, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        PersonType = dto.PersonType,
        DisplayName = dto.DisplayName.Trim(),
        LegalName = NullIfBlank(dto.LegalName),
        DocumentType = dto.DocumentType,
        DocumentNumber = dto.DocumentNumber,
        VerificationDigit = dto.VerificationDigit,
        Rut = NullIfBlank(dto.Rut),
        RequireApprovalForPdf = dto.RequireApprovalForPdf,
        IsActive = true,
        CreatedAt = now,
    };

    public static NewIdentityUser ToNewIdentityUser(this InitialAdminDto dto, TenantEntity tenant) => new()
    {
        TenantId = tenant.Id,
        Email = NormalizeEmail(dto.Email),
        FullName = AdminFullName(dto, tenant),
        TemporaryPassword = dto.TemporaryPassword,
        Role = UserRole.Admin,
    };

    public static TenantUserEntity ToInitialAdminEntity(this InitialAdminDto dto, TenantEntity tenant, string identityId, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        TenantId = tenant.Id,
        IdentityId = identityId,
        DocumentNumber = AdminDocumentNumber(dto, tenant),
        FullName = AdminFullName(dto, tenant),
        Email = NormalizeEmail(dto.Email),
        Role = UserRole.Admin,
        MustChangePassword = true,
        IsActive = true,
        CreatedAt = now,
    };

    public static ResultDto<CreateTenantResponseDto> ToResult(TenantEntity tenant, TenantUserEntity admin) =>
        ResultDto<CreateTenantResponseDto>.Success(new CreateTenantResponseDto(tenant.Id, admin.Id), Message.TenantCreated);

    private static string AdminDocumentNumber(InitialAdminDto dto, TenantEntity tenant) =>
        NullIfBlank(dto.DocumentNumber) ?? tenant.DocumentNumber;

    private static string AdminFullName(InitialAdminDto dto, TenantEntity tenant) =>
        NullIfBlank(dto.FullName) ?? tenant.DisplayName;

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

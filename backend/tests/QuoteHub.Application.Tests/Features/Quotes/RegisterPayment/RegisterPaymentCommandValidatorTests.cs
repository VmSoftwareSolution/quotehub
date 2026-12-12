using NSubstitute;
using QuoteHub.Application.Features.Quotes.RegisterPayment.Validators;
using QuoteHub.Application.Validation;
using QuoteHub.Domain.Messages;

namespace QuoteHub.Application.Tests.Features.Quotes.RegisterPayment;

public class RegisterPaymentCommandValidatorTests
{
    private readonly RegisterPaymentCommandValidator _validator;

    public RegisterPaymentCommandValidatorTests()
    {
        ValidationConventions.Apply();
        var timeProvider = Substitute.For<TimeProvider>();
        timeProvider.GetUtcNow().Returns(QuoteEntities.Now);
        _validator = new RegisterPaymentCommandValidator(timeProvider);
    }

    [Fact]
    public async Task Validate_ImageAndPdf_IsValid()
    {
        var command = RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m,
            RegisterPaymentCommands.Attachment(), RegisterPaymentCommands.Attachment("a.pdf", "application/pdf", RegisterPaymentCommands.Pdf));

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_WithoutAttachments_RequiresAtLeastOne()
    {
        var command = RegisterPaymentCommands.For(Guid.NewGuid(), 1);
        command = command with { Payment = command.Payment with { Attachments = [] } };

        var result = await _validator.ValidateAsync(command);

        var error = Assert.Single(result.Errors);
        Assert.Equal("attachments", error.PropertyName);
        Assert.Equal(Message.QuotePaymentAttachmentsRequired, error.ErrorMessage);
    }

    [Fact]
    public async Task Validate_MoreThanFiveAttachments_IsRejected()
    {
        var attachments = Enumerable.Range(0, FileSignatures.MaxAttachmentsPerPayment + 1).Select(_ => RegisterPaymentCommands.Attachment()).ToArray();

        var result = await _validator.ValidateAsync(RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m, attachments));

        Assert.Contains(result.Errors, error => error.ErrorMessage == Message.QuotePaymentAttachmentsTooMany);
    }

    [Fact]
    public async Task Validate_FileAboveFiveMegabytes_IsRejected()
    {
        var content = new byte[FileSignatures.MaxAttachmentSizeBytes + 1];
        RegisterPaymentCommands.Png.CopyTo(content, 0);

        var result = await _validator.ValidateAsync(RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m, RegisterPaymentCommands.Attachment(content: content)));

        Assert.Equal(Message.QuotePaymentAttachmentTooLarge, Assert.Single(result.Errors).ErrorMessage);
    }

    [Theory]
    [InlineData("image/gif")]
    [InlineData("application/zip")]
    public async Task Validate_UnsupportedType_IsRejected(string contentType)
    {
        var result = await _validator.ValidateAsync(RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m, RegisterPaymentCommands.Attachment(contentType: contentType)));

        Assert.Equal(Message.QuotePaymentAttachmentTypeInvalid, Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_ContentThatDoesNotMatchDeclaredType_IsRejected()
    {
        var disguised = RegisterPaymentCommands.Attachment("factura.png", "image/png", "MZ executable"u8.ToArray());

        var result = await _validator.ValidateAsync(RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m, disguised));

        var error = Assert.Single(result.Errors);
        Assert.Equal("attachments[0]", error.PropertyName);
        Assert.Equal(Message.QuotePaymentAttachmentTypeInvalid, error.ErrorMessage);
    }

    [Fact]
    public async Task Validate_EmptyFile_IsRejected()
    {
        var result = await _validator.ValidateAsync(RegisterPaymentCommands.For(Guid.NewGuid(), 1, 100m, RegisterPaymentCommands.Attachment(content: [])));

        Assert.Equal(Message.QuotePaymentAttachmentEmpty, Assert.Single(result.Errors).ErrorMessage);
    }
}

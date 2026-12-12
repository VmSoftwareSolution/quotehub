namespace QuoteHub.Application.Validation;

public static class FileSignatures
{
    public const int MaxAttachmentSizeBytes = 5 * 1024 * 1024;

    public const int MaxAttachmentsPerPayment = 5;

    private static readonly Dictionary<string, Func<byte[], bool>> _signatureByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = content => StartsWith(content, 0xFF, 0xD8, 0xFF),
        ["image/png"] = content => StartsWith(content, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A),
        ["image/webp"] = content => StartsWith(content, 0x52, 0x49, 0x46, 0x46) && content.Length > 12
            && content[8] == 0x57 && content[9] == 0x45 && content[10] == 0x42 && content[11] == 0x50,
        ["application/pdf"] = content => StartsWith(content, 0x25, 0x50, 0x44, 0x46),
    };

    private static readonly Dictionary<string, string> _extensionByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg",
        ["image/png"] = ".png",
        ["image/webp"] = ".webp",
        ["application/pdf"] = ".pdf",
    };

    public static bool IsAllowedAttachment(string contentType, byte[] content) =>
        _signatureByContentType.TryGetValue(contentType, out var matches) && matches(content);

    public static string ExtensionFor(string contentType) => _extensionByContentType[contentType];

    private static bool StartsWith(byte[] content, params byte[] signature) =>
        content.Length >= signature.Length && content.AsSpan(0, signature.Length).SequenceEqual(signature);
}

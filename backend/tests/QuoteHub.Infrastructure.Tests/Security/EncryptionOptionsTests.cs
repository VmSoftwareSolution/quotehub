using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Tests.Security;

public sealed class EncryptionOptionsTests
{
    private static readonly string ValidKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    [Fact]
    public void Validate_ValidSettings_HasNoErrors()
    {
        Assert.Empty(Errors(Options()));
    }

    public static TheoryData<EncryptionOptions, string> InvalidSettings => new()
    {
        { Options(activeKeyId: "v2"), "active key 'v2'" },
        { Options(key: Convert.ToBase64String(RandomNumberGenerator.GetBytes(16))), "Encryption:Keys:v1" },
        { Options(key: "no-es-base64"), "Encryption:Keys:v1" },
        { Options(lookupHashKey: string.Empty), "LookupHashKey" },
        { Options(activeKeyId: "v:1", keyId: "v:1"), "must not contain ':'" },
    };

    [Theory]
    [MemberData(nameof(InvalidSettings))]
    public void Validate_InvalidSettings_ExplainsTheProblem(EncryptionOptions options, string expected)
    {
        Assert.Contains(Errors(options), e => e.Contains(expected, StringComparison.Ordinal));
    }

    private static EncryptionOptions Options(string activeKeyId = "v1", string keyId = "v1", string? key = null, string? lookupHashKey = null) => new()
    {
        ActiveKeyId = activeKeyId,
        Keys = new() { [keyId] = key ?? ValidKey },
        LookupHashKey = lookupHashKey ?? ValidKey,
    };

    private static List<string> Errors(EncryptionOptions options) =>
        options.Validate(new ValidationContext(options)).Select(r => r.ErrorMessage ?? string.Empty).ToList();
}

using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Tests.Security;

public sealed class SensitiveDataProtectorTests
{
    private const string Cedula = "1023456789";

    private static readonly string KeyV1 = NewKey();
    private static readonly string KeyV2 = NewKey();
    private static readonly string LookupKey = NewKey();

    [Fact]
    public void Decrypt_ReturnsOriginalValue()
    {
        var protector = Protector();

        Assert.Equal(Cedula, protector.Decrypt(protector.Encrypt(Cedula)));
    }

    [Fact]
    public void Encrypt_DoesNotExposePlaintextAndIsTaggedWithActiveKey()
    {
        var encrypted = Protector().Encrypt(Cedula);

        Assert.DoesNotContain(Cedula, encrypted, StringComparison.Ordinal);
        Assert.StartsWith("v1:", encrypted, StringComparison.Ordinal);
    }

    [Fact]
    public void Encrypt_SameValueTwice_ProducesDifferentCiphertexts()
    {
        var protector = Protector();

        Assert.NotEqual(protector.Encrypt(Cedula), protector.Encrypt(Cedula));
    }

    [Fact]
    public void Decrypt_AfterRotatingActiveKey_StillReadsValuesFromPreviousKey()
    {
        var encryptedWithV1 = Protector().Encrypt(Cedula);
        var rotated = Protector(activeKeyId: "v2");

        Assert.Equal(Cedula, rotated.Decrypt(encryptedWithV1));
        Assert.StartsWith("v2:", rotated.Encrypt(Cedula), StringComparison.Ordinal);
    }

    [Fact]
    public void Decrypt_TamperedValue_Throws()
    {
        var encrypted = Protector().Encrypt(Cedula);
        var payload = Convert.FromBase64String(encrypted[3..]);
        payload[^1] ^= 0xFF;

        Assert.ThrowsAny<CryptographicException>(() => Protector().Decrypt($"v1:{Convert.ToBase64String(payload)}"));
    }

    [Theory]
    [InlineData("v9:AAAA")]
    [InlineData("sin-llave")]
    [InlineData("v1:AAAA")]
    public void Decrypt_UnknownKeyOrTruncatedValue_Throws(string value)
    {
        Assert.ThrowsAny<CryptographicException>(() => Protector().Decrypt(value));
    }

    [Fact]
    public void ComputeLookupHash_IsDeterministicAndHidesValue()
    {
        var hash = Protector().ComputeLookupHash(Cedula);

        Assert.Equal(hash, Protector(activeKeyId: "v2").ComputeLookupHash(Cedula));
        Assert.Equal(64, hash.Length);
        Assert.DoesNotContain(Cedula, hash, StringComparison.Ordinal);
    }

    [Fact]
    public void ComputeLookupHash_DependsOnTheLookupKey()
    {
        var otherKey = Protector(lookupHashKey: NewKey());

        Assert.NotEqual(Protector().ComputeLookupHash(Cedula), otherKey.ComputeLookupHash(Cedula));
    }

    private static SensitiveDataProtector Protector(string activeKeyId = "v1", string? lookupHashKey = null) =>
        new(Options.Create(new EncryptionOptions
        {
            ActiveKeyId = activeKeyId,
            Keys = new() { ["v1"] = KeyV1, ["v2"] = KeyV2 },
            LookupHashKey = lookupHashKey ?? LookupKey,
        }));

    private static string NewKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
}

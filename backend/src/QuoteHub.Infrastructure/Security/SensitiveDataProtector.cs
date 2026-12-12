using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace QuoteHub.Infrastructure.Security;
public sealed class SensitiveDataProtector
{
    public const char KeyIdSeparator = ':';

    private const int _nonceSize = 12;
    private const int _tagSize = 16;

    private readonly string _activeKeyId;
    private readonly Dictionary<string, byte[]> _keys;
    private readonly byte[] _lookupHashKey;

    public SensitiveDataProtector(IOptions<EncryptionOptions> options)
    {
        var settings = options.Value;
        _activeKeyId = settings.ActiveKeyId;
        _keys = settings.Keys.ToDictionary(k => k.Key, k => Convert.FromBase64String(k.Value), StringComparer.Ordinal);
        _lookupHashKey = Convert.FromBase64String(settings.LookupHashKey);
    }

    public string Encrypt(string plaintext)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plaintext);
        var payload = new byte[_nonceSize + _tagSize + plainBytes.Length];
        var nonce = payload.AsSpan(0, _nonceSize);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(_keys[_activeKeyId], _tagSize);
        aes.Encrypt(nonce, plainBytes, payload.AsSpan(_nonceSize + _tagSize), payload.AsSpan(_nonceSize, _tagSize));

        return $"{_activeKeyId}{KeyIdSeparator}{Convert.ToBase64String(payload)}";
    }

    public string Decrypt(string protectedValue)
    {
        var separatorIndex = protectedValue.IndexOf(KeyIdSeparator, StringComparison.Ordinal);
        if (separatorIndex <= 0 || !_keys.TryGetValue(protectedValue[..separatorIndex], out var key))
        {
            throw new CryptographicException("The value was encrypted with an unknown key.");
        }

        var payload = Convert.FromBase64String(protectedValue[(separatorIndex + 1)..]);
        if (payload.Length < _nonceSize + _tagSize)
        {
            throw new CryptographicException("The encrypted value is truncated.");
        }

        var plainBytes = new byte[payload.Length - _nonceSize - _tagSize];
        using var aes = new AesGcm(key, _tagSize);
        aes.Decrypt(payload.AsSpan(0, _nonceSize), payload.AsSpan(_nonceSize + _tagSize), payload.AsSpan(_nonceSize, _tagSize), plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }

    // El cifrado es aleatorio (mismo valor, texto distinto cada vez), así que no sirve para WHERE ni para índices
    // únicos. Esta huella es determinista y, al llevar llave, no se puede revertir probando todas las cédulas.
    public string ComputeLookupHash(string value) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(_lookupHashKey, Encoding.UTF8.GetBytes(value)));
}

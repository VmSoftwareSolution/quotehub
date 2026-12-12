using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Persistence.Converters;

internal sealed class EncryptedStringConverter(SensitiveDataProtector protector)
    : ValueConverter<string, string>(value => protector.Encrypt(value), value => protector.Decrypt(value));

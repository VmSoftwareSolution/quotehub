using System.ComponentModel.DataAnnotations;

namespace QuoteHub.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    [Required]
    [Url]
    public string ServiceUrl { get; init; } = string.Empty;

    [Required]
    public string Bucket { get; init; } = string.Empty;

    [Required]
    public string AccessKey { get; init; } = string.Empty;

    [Required]
    public string SecretKey { get; init; } = string.Empty;

    [Required]
    public string Region { get; init; } = "auto";

    public bool ForcePathStyle { get; init; }
}

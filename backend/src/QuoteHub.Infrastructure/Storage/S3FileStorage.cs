using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using QuoteHub.Application.Interfaces;

namespace QuoteHub.Infrastructure.Storage;

internal sealed class S3FileStorage(IAmazonS3 client, IOptions<StorageOptions> options) : IFileStorage
{
    private readonly IAmazonS3 _client = client;
    private readonly string _bucket = options.Value.Bucket;

    public async Task UploadAsync(string key, byte[] content, string contentType, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream(content, writable: false);

        await _client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = stream,
            ContentType = contentType,
            AutoCloseStream = false,
        }, cancellationToken);
    }

    public async Task<byte[]> DownloadAsync(string key, CancellationToken cancellationToken)
    {
        using var response = await _client.GetObjectAsync(_bucket, key, cancellationToken);
        using var buffer = new MemoryStream();
        await response.ResponseStream.CopyToAsync(buffer, cancellationToken);

        return buffer.ToArray();
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken) =>
        await _client.DeleteObjectAsync(_bucket, key, cancellationToken);
}

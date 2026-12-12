namespace QuoteHub.Application.Interfaces;

public interface IFileStorage
{
    Task UploadAsync(string key, byte[] content, string contentType, CancellationToken cancellationToken);

    Task<byte[]> DownloadAsync(string key, CancellationToken cancellationToken);

    Task DeleteAsync(string key, CancellationToken cancellationToken);
}

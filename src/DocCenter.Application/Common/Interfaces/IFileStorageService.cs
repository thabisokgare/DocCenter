namespace DocCenter.Application.Common.Interfaces;

/// <summary>Persists raw uploaded file bytes and returns a storage path/URI to record on the Document entity.</summary>
public interface IFileStorageService
{
    Task<string> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default);
}

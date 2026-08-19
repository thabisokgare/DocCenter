using DocCenter.Application.Common.Interfaces;

namespace DocCenter.Infrastructure.Services;

/// <summary>Stores uploaded files on local disk under a configured root folder. Swap for blob storage later.</summary>
public class LocalFileStorageService(string rootFolder) : IFileStorageService
{
    public async Task<string> SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(rootFolder);
        var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(fileName)}";
        var fullPath = Path.Combine(rootFolder, safeName);

        await using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return fullPath;
    }

    public Task<Stream> OpenReadAsync(string storagePath, CancellationToken cancellationToken = default)
    {
        Stream stream = File.OpenRead(storagePath);
        return Task.FromResult(stream);
    }
}

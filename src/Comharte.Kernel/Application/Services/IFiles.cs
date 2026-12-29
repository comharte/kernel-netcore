namespace Comharte.Kernel.Application.Services;

public interface IFiles
{
    Task EnsureDirectoryExistsAsync(string directory, CancellationToken cancellationToken);

    Task UploadAsync(FilePath filePath, Stream content, CancellationToken cancellationToken);

    Task<Stream> DownloadAsync(FilePath filePath, CancellationToken cancellationToken);

    Task DeleteAsync(FilePath filePath, CancellationToken cancellationToken);
}

public record FilePath
{
    public required string Directory { get; init; }

    public required Guid FileGlobalId { get; init; }
}

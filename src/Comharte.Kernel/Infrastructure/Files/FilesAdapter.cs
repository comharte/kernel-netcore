namespace Comharte.Kernel.Infrastructure.Files;

internal class FilesAdapter : IFiles
{
    private readonly IAzureBlobStorage _azureBlobStorage;

    private readonly ILogger<FilesAdapter> _logger;

    public FilesAdapter(IAzureBlobStorage azureBlobStorage, ILogger<FilesAdapter> logger)
    {
        _azureBlobStorage = azureBlobStorage;
        _logger = logger;
    }

    public async Task EnsureDirectoryExistsAsync(string directory, CancellationToken cancellationToken)
    {
        try
        {
            await _azureBlobStorage.EnsureContainerExistsAsync(directory, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to ensure directory {Directory} exists", directory);
            throw new InternalServiceException($"Failed to ensure directory {directory} exists", ex);
        }
    }

    public async Task DeleteAsync(FilePath filePath, CancellationToken cancellationToken)
    {
        try
        {
            await _azureBlobStorage.DeleteAsync(filePath.Directory, filePath.FileGlobalId.ToString(), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete file {FilePath}", filePath);
            throw new InternalServiceException($"Failed to delete file {filePath}", ex);
        }
    }

    public async Task<Stream> DownloadAsync(FilePath filePath, CancellationToken cancellationToken)
    {
        try
        {
            return await _azureBlobStorage.DownloadAsync(filePath.Directory, filePath.FileGlobalId.ToString(), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download file {FilePath}", filePath);
            throw new InternalServiceException($"Failed to download file {filePath}", ex);
        }
    }

    public async Task UploadAsync(FilePath filePath, Stream content, CancellationToken cancellationToken)
    {
        try
        {
            await _azureBlobStorage.UploadAsync(filePath.Directory, filePath.FileGlobalId.ToString(), content, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload file {FilePath}", filePath);
            throw new InternalServiceException($"Failed to upload file {filePath}", ex);
        }
    }
}

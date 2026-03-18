using Fixt.Application.Common;
using Fixt.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Fixt.Infrastructure.Services;

/// <summary>
/// Azure Blob Storage implementation.
/// TODO: Implement actual Azure Blob Storage operations.
/// </summary>
public class FileStorageService : IFileStorageService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(IConfiguration configuration, ILogger<FileStorageService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public Task<Result<string>> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        string container,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement Azure Blob Storage upload
        throw new NotImplementedException("Azure Blob Storage not yet configured");
    }

    public Task<Result<Stream>> DownloadAsync(
        string fileUrl,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement Azure Blob Storage download
        throw new NotImplementedException("Azure Blob Storage not yet configured");
    }

    public Task<Result> DeleteAsync(
        string fileUrl,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement Azure Blob Storage delete
        throw new NotImplementedException("Azure Blob Storage not yet configured");
    }

    public string GetPublicUrl(string container, string fileName)
    {
        var storageAccountName = _configuration["Azure:Storage:AccountName"];
        return $"https://{storageAccountName}.blob.core.windows.net/{container}/{fileName}";
    }
}

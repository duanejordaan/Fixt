using Fixt.Application.Common;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// File storage service for Azure Blob Storage.
/// </summary>
public interface IFileStorageService
{
    Task<Result<string>> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        string container,
        CancellationToken cancellationToken = default);

    Task<Result<Stream>> DownloadAsync(
        string fileUrl,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        string fileUrl,
        CancellationToken cancellationToken = default);

    string GetPublicUrl(string container, string fileName);
}

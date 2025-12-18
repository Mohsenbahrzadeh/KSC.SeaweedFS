using KSC.SeaweedFS.Core.Models;

namespace KSC.SeaweedFS.Core.Interfaces;

public interface IFileStorageService
{
    Task<FileUploadResult> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken);
}
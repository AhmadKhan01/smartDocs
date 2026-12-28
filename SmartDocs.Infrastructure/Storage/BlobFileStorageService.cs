using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SmartDocs.Application.Interfaces;

namespace SmartDocs.Infrastructure.Storage;

public class BlobFileStorageService : IFileStorageService
{
    private readonly BlobContainerClient _containerClient;

    public BlobFileStorageService(BlobContainerClient containerClient)
    {
        _containerClient = containerClient;
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
    {
        await _containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

        var blobClient = _containerClient.GetBlobClient(fileName);

        var headers = new BlobHttpHeaders
        {
            ContentType = contentType
        };

        await blobClient.UploadAsync(fileStream, new BlobUploadOptions
        {
            HttpHeaders = headers
        });

        return fileName;
    }
}

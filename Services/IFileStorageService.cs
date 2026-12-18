using System;

namespace BlumbitMktC.Services;

public interface IFileStorageService
{
    Task UploadAsync(Stream content, long length, string filename, string contentType);
    Task DownloadAsync(string key);
    Task GetMetadataAsync(string key);
    Task DeleteAsync(string key);

}

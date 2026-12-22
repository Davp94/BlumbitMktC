using System;
using BlumbitMktC.Common;
using BlumbitMktC.Dto.File;

namespace BlumbitMktC.Services;

public interface IFileStorageService
{
    Task<StoredFile> UploadAsync(Stream content, long length, string filename, string contentType);
    Task<DownloadedFile> DownloadAsync(string key);
    Task<FileMetaData> GetMetadataAsync(string key);
    Task DeleteAsync(string key);

}

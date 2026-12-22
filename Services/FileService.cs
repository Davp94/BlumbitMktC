using System;
using Amazon.S3;
using Amazon.S3.Model;
using BlumbitMktC.Common;
using BlumbitMktC.Configs;
using BlumbitMktC.Dto.File;
using Microsoft.Extensions.Options;

namespace BlumbitMktC.Services;

public class FileService(IAmazonS3 s3, 
IOptions<S3Options> options) : IFileStorageService
{
    private readonly S3Options _options = options.Value;
    public async Task<StoredFile> UploadAsync(Stream content, long length, string filename, string contentType)
    {
        var key = $"{Guid.NewGuid()}{filename}";

        var request = new PutObjectRequest
        {
            BucketName = _options.BucketName,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            UseChunkEncoding = false
        };
        request.Metadata["original-filename"] = Uri.EscapeDataString(filename);

        await s3.PutObjectAsync(request);
        return new StoredFile(key, filename, contentType, length);
    }

    public async Task<DownloadedFile> DownloadAsync(string key)
    {
        var response = await s3.GetObjectAsync(_options.BucketName, key);
        return new DownloadedFile(response, response.Metadata["original-filename"], 
        response.Headers.ContentType ?? "application/octet-stream");
    }

    public async Task<FileMetaData> GetMetadataAsync(string key)
    {
        var response = await s3.GetObjectMetadataAsync(_options.BucketName, key);
        return new FileMetaData(
            key,
            response.Metadata["original-filename"],
            response.Headers.ContentType ?? "application/octet-stream",
            response.ContentLength,
            response.LastModified
        );
    }

    public async Task DeleteAsync(string key)
    {
        await s3.DeleteObjectAsync(_options.BucketName, key);
    }


}

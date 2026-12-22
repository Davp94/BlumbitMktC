using System;
using Amazon.S3.Model;

namespace BlumbitMktC.Common;

public class DownloadedFile : IDisposable
{
    private readonly GetObjectResponse _response;

    public DownloadedFile(GetObjectResponse response, string fileName, string contentType)
    {
        _response = response;
        FileName = fileName;
        ContentType = contentType;
    }

    public Stream Content => _response.ResponseStream;
    public string FileName {get; }
    public string ContentType { get;}

    public void Dispose()
    {
        _response.Dispose();
    }
}

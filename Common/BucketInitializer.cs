using System;
using Amazon.S3;
using Amazon.S3.Model;
using BlumbitMktC.Configs;
using Microsoft.Extensions.Options;

namespace BlumbitMktC.Common;

public class BucketInitializer(IAmazonS3 s3, IOptions<S3Options> options) : IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        var bucket = options.Value.BucketName;
        try
        {
            var buckets = await s3.ListBucketsAsync(ct);
            if(buckets.Buckets.Any(b=>b.BucketName == bucket)==true)
            {
                return;
            }
            await s3.PutBucketAsync(new PutBucketRequest {BucketName = bucket}, ct);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public Task StopAsync(CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}

using System;

namespace BlumbitMktC.Configs;

public class S3Options
{
    public const string SectionName = "S3";
    public string ServiceUrl { get; set; }

    public string AccessKey { get; set; }

    public string Secretkey { get; set; }

    public string BucketName { get; set; }

    public string Region { get; set; }

    public int MaxFileSizeMb { get; set; } = 50;

}

using System;

namespace BlumbitMktC.Configs;

public class JwtSetting
{
    public string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string ExpirationMinutes { get; set; } = string.Empty;
}

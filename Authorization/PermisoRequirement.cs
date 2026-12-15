using System;
using Microsoft.AspNetCore.Authorization;

namespace BlumbitMktC.Authorization;

public class PermisoRequirement(string subject, string action) : IAuthorizationRequirement
{
    public string Subject { get; } = subject.Trim().ToLower();
    public string Action { get; } = subject.Trim().ToLower();
}

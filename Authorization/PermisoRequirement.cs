using System;
using Microsoft.AspNetCore.Authorization;

namespace BlumbitMktC.Authorization;

public class PermisoRequirement(string subject, string action) : IAuthorizationRequirement
{
    public string Subject { get; } = subject.Trim().ToLowerInvariant();
    public string Action { get; } = action.Trim().ToLowerInvariant();
}

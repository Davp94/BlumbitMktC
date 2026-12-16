using System;
using Microsoft.AspNetCore.Authorization;

namespace BlumbitMktC.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class PermisoAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "permiso";

    public PermisoAttribute(string subject, string action)
    {
        Policy = $"{PolicyPrefix}{subject.Trim().ToLowerInvariant()}:{action.Trim().ToLowerInvariant()}";
    }
}

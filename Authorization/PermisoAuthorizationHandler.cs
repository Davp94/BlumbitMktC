using System;
using BlumbitMktC.Services;
using Microsoft.AspNetCore.Authorization;

namespace BlumbitMktC.Authorization;

public class PermisoAuthorizationHandler : AuthorizationHandler<PermisoRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, 
    PermisoRequirement requirement)
    {
        if(context.User.Identity.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        var requiredPermiso = $"{requirement.Subject}:{requirement.Action}";

        var hasPermiso = context.User.Claims.Any(c=>
            c.Type == AuthClaims.Permission && c.Value == requiredPermiso.ToString()
        );

        if(hasPermiso)
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}

using System;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Exceptions;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Error inesperado en servicio",
            Detail = exception.ToString()
        };
        problem.Extensions["errorCode"] = "internal_server_error";

        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
           HttpContext = httpContext,
           Exception = exception,
           ProblemDetails = problem 
        });
        return true;
    }
}

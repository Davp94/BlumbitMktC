using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BlumbitMktC.Exceptions;

public class AppExceptionHandler(
    IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code, detail) = exception switch
        {
            AppException e => (e.StatusCode, e.ErrorCode, e.Message),
            BadHttpRequestException e => (e.StatusCode, "bad_request",
            "La petición no puede ser ejecutada."),
            _=>(0,"","")
        };
        
        if (status == 0 ) return false;
        
        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails { Status = status, Detail = detail};
        problem.Extensions["errorCode"] = code;

        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem
        });
        return true;
  
    }
}

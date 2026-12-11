using System;

namespace BlumbitMktC.Exceptions;

public abstract class AppException(string message, int statusCode, string errorCode) 
: Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public string ErrorCode { get; } = errorCode;
}

public sealed class ConflictException(string message) 
: AppException(message, StatusCodes.Status409Conflict, "conflict");

public sealed class NotFoundException(string resource, object id) 
: AppException($"{resource} '{id} no fue encontrado'", StatusCodes.Status404NotFound, "Resource Not found");

public sealed class BusinessRuleException(string message, string errorCode) 
: AppException(message, StatusCodes.Status422UnprocessableEntity, errorCode);

public sealed class UnauthorizedException(string message)
: AppException (message, StatusCodes.Status401Unauthorized, "unauthorized");




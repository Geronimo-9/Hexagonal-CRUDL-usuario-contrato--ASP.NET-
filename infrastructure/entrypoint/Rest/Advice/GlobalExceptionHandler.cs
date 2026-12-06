using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Advice;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var rootMessage = exception.InnerException is not null
            ? $"{exception.GetType().Name}: {exception.Message} | Inner ({exception.InnerException.GetType().Name}): {exception.InnerException.Message}"
            : $"{exception.GetType().Name}: {exception.Message}";

        var (statusCode, message) = exception switch
        {
            CommandValidationException ex => (HttpStatusCode.BadRequest, ex.Message),
            UserNotFoundException ex => (HttpStatusCode.NotFound, ex.Message),
            ContratoNotFoundException ex => (HttpStatusCode.NotFound, ex.Message),
            UserAlreadyExistsException ex => (HttpStatusCode.Conflict, ex.Message),
            InvalidCredentialsException ex => (HttpStatusCode.Unauthorized, ex.Message),
            DomainException ex => (HttpStatusCode.BadRequest, ex.Message),
            _ => (HttpStatusCode.InternalServerError, rootMessage)
        };

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";

        var errorResponse = new ApiErrorResponse((int)statusCode, message);

        await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
        return true;
    }
}
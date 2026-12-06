using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Microsoft.AspNetCore.Http;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public sealed class RestAccessDeniedHandler
{
    private const string ForbiddenMessage = "No tiene permisos para realizar esta operacion.";

    public async Task HandleAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken = default)
    {
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
        httpContext.Response.ContentType = "application/json";

        var error = new ApiErrorResponse(StatusCodes.Status403Forbidden, ForbiddenMessage);
        await httpContext.Response.WriteAsJsonAsync(error, cancellationToken);
    }
}

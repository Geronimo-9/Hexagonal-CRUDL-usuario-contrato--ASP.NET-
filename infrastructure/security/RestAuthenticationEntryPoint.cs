using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Microsoft.AspNetCore.Http;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public sealed class RestAuthenticationEntryPoint
{
    private const string UnauthorizedMessage = "Autenticacion requerida o token invalido.";

    public async Task CommenceAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken = default)
    {
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        httpContext.Response.ContentType = "application/json";

        var error = new ApiErrorResponse(StatusCodes.Status401Unauthorized, UnauthorizedMessage);
        await httpContext.Response.WriteAsJsonAsync(error, cancellationToken);
    }
}

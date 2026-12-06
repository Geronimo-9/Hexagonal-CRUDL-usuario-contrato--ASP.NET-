using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Services.Dto.Commands;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Jcaa.UsersManagement.Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Controller;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Tags("Auth")]
public sealed class AuthRestController : ControllerBase
{
    private const string BearerTokenType = "Bearer";

    private readonly ILoginUseCase _loginUseCase;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthRestController(
        ILoginUseCase loginUseCase,
        IJwtTokenService jwtTokenService)
    {
        _loginUseCase = loginUseCase;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Autenticar usuario y obtener un token JWT.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [EndpointSummary("Autenticar usuario y obtener un token JWT")]
    [ProducesResponseType(typeof(LoginRestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LoginRestResponse>> LoginAsync(
        [FromBody] LoginRestRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _loginUseCase.ExecuteAsync(
            new LoginCommand(request.Email, request.Password),
            cancellationToken);

        var response = new LoginRestResponse(
            _jwtTokenService.Generate(user),
            BearerTokenType,
            _jwtTokenService.ExpirationSeconds);

        return Ok(response);
    }
}

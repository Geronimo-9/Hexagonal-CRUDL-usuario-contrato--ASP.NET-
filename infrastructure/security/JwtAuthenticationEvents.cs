using System.IdentityModel.Tokens.Jwt;
using UsersManagement.Domain.Enums;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Jcaa.UsersManagement.Infrastructure.Security;

/// <summary>
/// Equivalente en ASP.NET Core a JwtAuthenticationFilter + hooks de 401/403 de Spring Security.
/// Valida que los claims 'sub' y 'role' sean válidos y delega respuestas 401/403 en formato ApiErrorResponse.
/// </summary>
public sealed class JwtAuthenticationEvents : JwtBearerEvents
{
    private readonly RestAuthenticationEntryPoint _authenticationEntryPoint;
    private readonly RestAccessDeniedHandler _accessDeniedHandler;

    public JwtAuthenticationEvents(
        RestAuthenticationEntryPoint authenticationEntryPoint,
        RestAccessDeniedHandler accessDeniedHandler)
    {
        _authenticationEntryPoint = authenticationEntryPoint;
        _accessDeniedHandler = accessDeniedHandler;
    }

    public override Task TokenValidated(TokenValidatedContext context)
    {
        var userId = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var roleClaim = context.Principal?.FindFirst(JwtTokenService.RoleClaim)?.Value;

        if (string.IsNullOrWhiteSpace(userId)
            || string.IsNullOrWhiteSpace(roleClaim)
            || !Enum.TryParse<UserRole>(roleClaim, ignoreCase: true, out _))
        {
            context.Fail("Token contains invalid or missing subject/role claims.");
        }

        return Task.CompletedTask;
    }

    public override async Task Challenge(JwtBearerChallengeContext context)
    {
        context.HandleResponse();
        await _authenticationEntryPoint.CommenceAsync(
            context.HttpContext,
            context.HttpContext.RequestAborted);
    }

    public override async Task Forbidden(ForbiddenContext context)
    {
        await _accessDeniedHandler.HandleAsync(
            context.HttpContext,
            context.HttpContext.RequestAborted);
    }
}

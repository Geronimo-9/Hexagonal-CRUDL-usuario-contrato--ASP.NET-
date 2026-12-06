using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public static class SecurityConfig
{
    public static IServiceCollection AddSecurityConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtProperties>()
            .Bind(configuration.GetSection(JwtProperties.SectionName))
            .Validate(
                props => !string.IsNullOrWhiteSpace(props.Secret) && props.ExpirationSeconds > 0,
                $"Section '{JwtProperties.SectionName}' requires a valid Base64 Secret and ExpirationSeconds > 0.")
            .ValidateOnStart();

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<RestAuthenticationEntryPoint>();
        services.AddSingleton<RestAccessDeniedHandler>();
        services.AddScoped<JwtAuthenticationEvents>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IJwtTokenService>((options, jwtTokenService) =>
            {
                options.MapInboundClaims = false;
                options.SaveToken = false;
                options.TokenValidationParameters = jwtTokenService.CreateTokenValidationParameters();
                options.EventsType = typeof(JwtAuthenticationEvents);
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                AuthorizationPolicies.AdminOnly,
                policy => policy.RequireRole(SecurityRoles.Admin));

            options.AddPolicy(
                AuthorizationPolicies.AdminOrReviewer,
                policy => policy.RequireRole(SecurityRoles.Admin, SecurityRoles.Reviewer));

            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.Configure<MvcOptions>(options =>
        {
            options.Conventions.Add(new SecurityAuthorizationConvention());
        });

        return services;
    }
}

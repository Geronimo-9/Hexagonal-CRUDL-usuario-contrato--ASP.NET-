using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Jcaa.UsersManagement.Infrastructure.Config;

/// <summary>
/// Configura el mecanismo de autenticación Bearer JWT expuesto por OpenAPI y Swagger UI.
/// </summary>
public static class OpenApiConfig
{
    public const string BearerAuth = "bearerAuth";

    public static IServiceCollection AddOpenApiConfiguration(
        this IServiceCollection services,
        string title = "Users Management API",
        string version = "v1")
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(version, new OpenApiInfo
            {
                Title = title,
                Version = version
            });

            options.AddSecurityDefinition(BearerAuth, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT obtenido en POST /api/auth/login. Ingrese solamente el token.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = BearerAuth
                        }
                    },
                    Array.Empty<string>()
                }
            });

            var xmlFile = $"{Assembly.GetEntryAssembly()?.GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }
}
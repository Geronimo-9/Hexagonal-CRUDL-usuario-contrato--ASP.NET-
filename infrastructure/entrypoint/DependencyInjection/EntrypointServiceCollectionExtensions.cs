using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Advice;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.DependencyInjection;

public static class EntrypointServiceCollectionExtensions
{
    public static IServiceCollection AddRestEntrypoint(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value?.Errors.Count > 0)
                    .SelectMany(entry => entry.Value!.Errors.Select(error =>
                        string.IsNullOrWhiteSpace(entry.Key)
                            ? error.ErrorMessage
                            : $"{entry.Key}: {error.ErrorMessage}"));

                var message = string.Join(", ", errors);
                var response = new ApiErrorResponse(StatusCodes.Status400BadRequest, message);

                return new BadRequestObjectResult(response);
            };
        });

        return services;
    }

    public static IServiceCollection AddDesktopEntrypoint(this IServiceCollection services)
    {
        services.AddSingleton<ConsoleIO>();
        services.AddScoped<UserController>();
        services.AddScoped<ContratoController>();
        services.AddScoped<UserManagementCli>();
        services.AddScoped<ContratoManagementCli>();

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Services;
using UsersManagement.Application.Validation;

namespace UsersManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IObjectValidator, DataAnnotationsObjectValidator>();

        services.AddScoped<EmailNotificationService>();

        services.AddScoped<ICreateContratoUseCase, CreateContratoService>();
        services.AddScoped<ICreateUserUseCase, CreateUserService>();
        services.AddScoped<IDeleteContratoUseCase, DeleteContratoService>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserService>();
        services.AddScoped<IGetAllContratoUseCase, GetAllContratoService>();
        services.AddScoped<IGetAllUsersUseCase, GetAllUsersService>();
        services.AddScoped<IGetContratoByIdUseCase, GetContratoByIdService>();
        services.AddScoped<IGetUserByIdUseCase, GetUserByIdService>();
        services.AddScoped<ILoginUseCase, LoginService>();
        services.AddScoped<IUpdateContratoUseCase, UpdateContratoService>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserService>();

        return services;
    }
}

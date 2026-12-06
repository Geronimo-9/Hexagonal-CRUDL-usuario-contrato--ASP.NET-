using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UsersManagement.Application.Ports.Out;
using Jcaa.UsersManagement.Infrastructure.Adapter.Email;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Repository;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.DependencyInjection;

public static class AdapterServiceCollectionExtensions
{
    public static IServiceCollection AddAdapters(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<UserRepositoryMySql>();
        services.AddScoped<ISaveUserPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());
        services.AddScoped<IGetUserByIdPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());
        services.AddScoped<IGetUserByEmailPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());
        services.AddScoped<IGetAllUsersPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());
        services.AddScoped<IUpdateUserPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());
        services.AddScoped<IDeleteUserPort>(sp => sp.GetRequiredService<UserRepositoryMySql>());

        services.AddScoped<ContratoRepositoryMySql>();
        services.AddScoped<ISaveContratoPort>(sp => sp.GetRequiredService<ContratoRepositoryMySql>());
        services.AddScoped<IGetContratoByIdPort>(sp => sp.GetRequiredService<ContratoRepositoryMySql>());
        services.AddScoped<IGetAllContratoPort>(sp => sp.GetRequiredService<ContratoRepositoryMySql>());
        services.AddScoped<IUpdateContratoPort>(sp => sp.GetRequiredService<ContratoRepositoryMySql>());
        services.AddScoped<IDeleteContratoPort>(sp => sp.GetRequiredService<ContratoRepositoryMySql>());

        services.AddScoped<IEmailSenderPort, SmtpEmailSenderAdapter>();

        return services;
    }
}
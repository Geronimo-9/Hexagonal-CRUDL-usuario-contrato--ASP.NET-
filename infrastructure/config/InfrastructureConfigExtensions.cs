using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Jcaa.UsersManagement.Infrastructure.Config;

public static class InfrastructureConfigExtensions
{
    public static IServiceCollection AddInfrastructureConfig(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMySqlDataSource(configuration);
        services.AddSmtpConfiguration(configuration);
        services.AddAsyncNotifications(configuration);
        services.AddOpenApiConfiguration();
        return services;
    }
}
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Config;

public static class DataSourceConfig
{
    private const uint MaximumPoolSize = 10;
    private const uint MinimumPoolSize = 2;
    private const uint ConnectionTimeoutSeconds = 30;

    private const string LogDataSourceInit =
        "[DataSourceConfig] DataSource inicializado. host={Host} port={Port}";

    public static IServiceCollection AddMySqlDataSource(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DatabaseConfig>(configuration.GetSection(DatabaseConfig.SectionName));

        services.Replace(ServiceDescriptor.Singleton(sp =>
        {
            try
            {
                var config = sp.GetRequiredService<IOptions<DatabaseConfig>>().Value;
                ValidateDatabaseConfig(config);

                var connectionStringBuilder = new MySqlConnectionStringBuilder(config.BuildConnectionString())
                {
                    Pooling = true,
                    GuidFormat = MySqlGuidFormat.None,
                    MaximumPoolSize = MaximumPoolSize,
                    MinimumPoolSize = MinimumPoolSize,
                    ConnectionTimeout = ConnectionTimeoutSeconds
                };

                var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DataSourceConfig));
                logger.LogInformation(LogDataSourceInit, config.Host, config.Port);

                return new MySqlDataSource(connectionStringBuilder.ConnectionString);
            }
            catch (ConfigurationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw ConfigurationException.BecauseLoadFailed(exception);
            }
        }));

        return services;
    }

    private static void ValidateDatabaseConfig(DatabaseConfig config)
    {
        if (string.IsNullOrWhiteSpace(config.Host)
            || string.IsNullOrWhiteSpace(config.DatabaseName)
            || string.IsNullOrWhiteSpace(config.Username))
        {
            throw ConfigurationException.BecauseInvalidConfiguration(
                $"Section '{DatabaseConfig.SectionName}' requires Host, DatabaseName, and Username.");
        }
    }
}


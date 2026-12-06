using Jcaa.UsersManagement.Infrastructure.Adapter.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Jcaa.UsersManagement.Infrastructure.Config;

public static class SmtpConfiguration
{
    public static IServiceCollection AddSmtpConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<SmtpConfig>()
            .Bind(configuration.GetSection(SmtpConfig.SectionName))
            .Validate(
                config =>
                    !string.IsNullOrWhiteSpace(config.Host)
                    && config.Port > 0
                    && !string.IsNullOrWhiteSpace(config.FromAddress),
                $"Section '{SmtpConfig.SectionName}' requires Host, Port (> 0), and FromAddress.")
            .ValidateOnStart();

        services.TryAddSingleton(sp =>
        {
            try
            {
                return sp.GetRequiredService<IOptions<SmtpConfig>>().Value;
            }
            catch (Exception exception)
            {
                throw ConfigurationException.BecauseLoadFailed(exception);
            }
        });

        return services;
    }
}

namespace Jcaa.UsersManagement.Infrastructure.Config;

public sealed class ConfigurationException : Exception
{
    private const string MessageLoad = "Failed to load the application configuration.";

    private ConfigurationException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }

    public static ConfigurationException BecauseLoadFailed(Exception cause) =>
        new(MessageLoad, cause);

    public static ConfigurationException BecauseInvalidConfiguration(string details) =>
        new($"{MessageLoad} {details}");
}

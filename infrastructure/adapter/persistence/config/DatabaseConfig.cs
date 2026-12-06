using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Config;

public sealed record DatabaseConfig
{
    public const string SectionName = "Database";

    public string Host { get; init; } = string.Empty;
    public uint Port { get; init; } = 3306;
    public string DatabaseName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string SslMode { get; init; } = "Preferred";

    public string BuildConnectionString()
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = Host,
            Port = Port,
            Database = DatabaseName,
            UserID = Username,
            Password = Password,
            SslMode = Enum.TryParse<MySqlSslMode>(SslMode, ignoreCase: true, out var parsedSslMode)
                ? parsedSslMode
                : MySqlSslMode.Preferred,
            AllowPublicKeyRetrieval = true
        };

        return builder.ConnectionString;
    }
}

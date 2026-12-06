namespace Jcaa.UsersManagement.Infrastructure.Security;

public sealed record JwtProperties
{
    public const string SectionName = "Jwt";

    public string Secret { get; init; } = string.Empty;
    public long ExpirationSeconds { get; init; } = 3600;
}

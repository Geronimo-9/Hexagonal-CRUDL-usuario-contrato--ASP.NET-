namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

public sealed record LoginRestResponse(
    string AccessToken,
    string TokenType,
    long ExpiresIn);

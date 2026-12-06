namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

public sealed record UserRestResponse(
    string Id,
    string Name,
    string Email,
    string Role,
    string Status);

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

public sealed record CreateUserRequest(
    string Id,
    string Name,
    string Email,
    string Password,
    string Role);

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

public sealed record UpdateUserRequest(
    string Id,
    string Name,
    string Email,
    string? Password,
    string Role,
    string Status);

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

public sealed record UserResponse(
    string Id,
    string Name,
    string Email,
    string Role,
    string Status);

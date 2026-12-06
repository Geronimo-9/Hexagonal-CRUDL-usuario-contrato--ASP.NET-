namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

public sealed record LoginRequest(
    string Email,
    string Password);

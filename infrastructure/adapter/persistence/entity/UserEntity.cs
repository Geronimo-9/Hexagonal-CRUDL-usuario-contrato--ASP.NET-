namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Entity;

public sealed record UserEntity(
    string Id,
    string Name,
    string Email,
    string Password,
    string Role,
    string Status,
    string? CreatedAt,
    string? UpdatedAt);

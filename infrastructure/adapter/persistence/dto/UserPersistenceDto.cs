namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Dto;

public sealed record UserPersistenceDto(
    string Id,
    string Name,
    string Email,
    string Password,
    string Role,
    string Status,
    string? CreatedAt,
    string? UpdatedAt);

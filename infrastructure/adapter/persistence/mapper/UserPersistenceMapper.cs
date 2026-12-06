using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Dto;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Entity;
using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Mapper;

public static class UserPersistenceMapper
{
    public static UserPersistenceDto FromModelToDto(UserModel user) =>
        new(
            user.Id.Value,
            user.Name.Value,
            user.Email.Value,
            user.Password.Value,
            user.Role.ToString(),
            user.Status.ToString(),
            null,
            null);

    public static UserEntity FromReaderToEntity(MySqlDataReader reader) =>
        new(
            reader.GetValue(reader.GetOrdinal("id")).ToString()!,
            reader.GetString("name"),
            reader.GetString("email"),
            reader.GetString("password"),
            reader.GetString("role"),
            reader.GetString("status"),
            GetNullableTimestampAsString(reader, "created_at"),
            GetNullableTimestampAsString(reader, "updated_at"));

    public static UserModel FromEntityToModel(UserEntity entity) =>
        new(
            new UserId(entity.Id),
            new UserName(entity.Name),
            new UserEmail(entity.Email),
            UserPassword.FromHash(entity.Password),
            Enum.Parse<UserRole>(entity.Role, ignoreCase: true),
            Enum.Parse<UserStatus>(entity.Status, ignoreCase: true));

    public static UserModel FromReaderToModel(MySqlDataReader reader) =>
        FromEntityToModel(FromReaderToEntity(reader));

    public static async Task<IReadOnlyList<UserModel>> FromReaderToModelListAsync(
        MySqlDataReader reader,
        CancellationToken cancellationToken = default)
    {
        var users = new List<UserModel>();
        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(FromReaderToModel(reader));
        }

        return users;
    }

    private static string? GetNullableTimestampAsString(MySqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        return value is DateTime dateTime ? dateTime.ToString("O") : value.ToString();
    }
}


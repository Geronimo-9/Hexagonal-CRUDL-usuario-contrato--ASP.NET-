using System;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services.Mappers;

public static class UserApplicationMapper
{
    public static UserModel FromCreateCommandToModel(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return UserModel.Create(
            new UserId(command.Id),
            new UserName(command.Name),
            new UserEmail(command.Email),
            UserPassword.FromPlainText(command.Password),
            UserRoleExtensions.FromString(command.Role));
    }

    public static UserModel FromUpdateCommandToModel(
        UpdateUserCommand command,
        UserPassword currentPassword)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(currentPassword);

        var passwordToUse = ResolvePassword(command.Password, currentPassword);

        return new UserModel(
            new UserId(command.Id),
            new UserName(command.Name),
            new UserEmail(command.Email),
            passwordToUse,
            UserRoleExtensions.FromString(command.Role),
            UserStatusExtensions.FromString(command.Status));
    }

    public static UserId FromGetUserByIdQueryToUserId(GetUserByIdQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new UserId(query.Id);
    }

    public static UserId FromDeleteCommandToUserId(DeleteUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        return new UserId(command.Id);
    }

    private static UserPassword ResolvePassword(
        string? newPlainPassword,
        UserPassword currentPassword)
    {
        if (string.IsNullOrWhiteSpace(newPlainPassword))
        {
            return currentPassword;
        }

        return UserPassword.FromPlainText(newPlainPassword);
    }
}

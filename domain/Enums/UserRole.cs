using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.Enums;

public enum UserRole
{
    ADMIN,
    MEMBER,
    REVIEWER
}

public static class UserRoleExtensions
{
    public static UserRole FromString(string? value)
    {
        if (value is not null)
        {
            foreach (var role in Enum.GetValues<UserRole>())
            {
                if (role.ToString().Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return role;
                }
            }
        }

        throw InvalidUserRoleException.BecauseValueIsInvalid(value);
    }
}

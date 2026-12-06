using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.Enums;

public enum UserStatus
{
    ACTIVE,
    INACTIVE,
    PENDING,
    BLOCKED
}

public static class UserStatusExtensions
{
    public static UserStatus FromString(string? value)
    {
        if (value is not null)
        {
            foreach (var status in Enum.GetValues<UserStatus>())
            {
                if (status.ToString().Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }
            }
        }

        throw InvalidUserStatusException.BecauseValueIsInvalid(value);
    }
}

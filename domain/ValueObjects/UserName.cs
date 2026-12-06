using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects;

public sealed record UserName
{
    private const int MinimumLength = 3;

    public string Value { get; }

    public UserName(string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "UserName cannot be null");
        }

        var normalizedValue = value.Trim();
        ValidateNotEmpty(normalizedValue);
        ValidateMinimumLength(normalizedValue);
        Value = normalizedValue;
    }

    private static void ValidateNotEmpty(string normalizedValue)
    {
        if (normalizedValue.Length == 0)
        {
            throw InvalidUserNameException.BecauseValueIsEmpty();
        }
    }

    private static void ValidateMinimumLength(string normalizedValue)
    {
        if (normalizedValue.Length < MinimumLength)
        {
            throw InvalidUserNameException.BecauseLengthIsTooShort(MinimumLength);
        }
    }

    public override string ToString() => Value;
}

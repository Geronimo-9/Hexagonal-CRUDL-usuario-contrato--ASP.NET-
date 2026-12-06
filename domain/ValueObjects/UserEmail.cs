using System;
using System.Text.RegularExpressions;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects;

public sealed record UserEmail
{
    private static readonly Regex EmailPattern = new(
        @"\A[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}\z",
        RegexOptions.Compiled);

    public string Value { get; }

    public UserEmail(string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "UserEmail cannot be null");
        }

        var normalizedValue = value.Trim().ToLowerInvariant();
        ValidateNotEmpty(normalizedValue);
        ValidateFormat(normalizedValue);
        Value = normalizedValue;
    }

    private static void ValidateNotEmpty(string normalizedValue)
    {
        if (normalizedValue.Length == 0)
        {
            throw InvalidUserEmailException.BecauseValueIsEmpty();
        }
    }

    private static void ValidateFormat(string normalizedValue)
    {
        if (!EmailPattern.IsMatch(normalizedValue))
        {
            throw InvalidUserEmailException.BecauseFormatIsInvalid(normalizedValue);
        }
    }

    public override string ToString() => Value;
}

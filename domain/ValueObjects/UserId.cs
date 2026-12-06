using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects;

public sealed record UserId
{
    public string Value { get; }

    public UserId(string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "UserId cannot be null");
        }

        var normalizedValue = value.Trim();
        ValidateNotEmpty(normalizedValue);
        // Asigna el valor normalizado a la propiedad
        Value = normalizedValue;
    }

    private static void ValidateNotEmpty(string normalizedValue)
    {
        if (normalizedValue.Length == 0)
        {
            throw InvalidUserIdException.BecauseValueIsEmpty();
        }
    }

    public override string ToString() => Value;
}

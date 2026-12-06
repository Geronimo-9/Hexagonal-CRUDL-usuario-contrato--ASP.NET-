using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects;

public sealed class UserPassword : IEquatable<UserPassword>
{
    private const int MinimumLength = 8;
    private const int BcryptCost = 12;

    public string Value { get; }

    private UserPassword(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Crea un UserPassword desde texto plano: valida y aplica hash BCrypt.
    /// Usar cuando el usuario crea o cambia su contraseña.
    /// </summary>
    public static UserPassword FromPlainText(string plainText)
    {
        if (plainText is null)
        {
            throw new ArgumentNullException(nameof(plainText), "Password cannot be null");
        }

        var normalizedValue = plainText.Trim();
        ValidateNotEmpty(normalizedValue);
        ValidateMinimumLength(normalizedValue);

        var hash = BCrypt.Net.BCrypt.HashPassword(normalizedValue, BcryptCost);
        return new UserPassword(hash);
    }

    /// <summary>
    /// Crea un UserPassword desde un hash ya almacenado en base de datos.
    /// No re-valida ni re-hashea.
    /// </summary>
    public static UserPassword FromHash(string hash)
    {
        if (hash is null)
        {
            throw new ArgumentNullException(nameof(hash), "Password hash cannot be null");
        }

        return new UserPassword(hash);
    }

    /// <summary>
    /// Verifica un texto plano contra el hash BCrypt almacenado.
    /// </summary>
    public bool VerifyPlain(string plainText)
    {
        if (plainText is null)
        {
            throw new ArgumentNullException(nameof(plainText), "Plain password cannot be null");
        }

        var normalizedPlain = plainText.Trim();
        return BCrypt.Net.BCrypt.Verify(normalizedPlain, Value);
    }

    public bool Equals(UserPassword? other)
    {
        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (other is null)
        {
            return false;
        }

        return string.Equals(Value, other.Value, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as UserPassword);

    public override int GetHashCode() => HashCode.Combine(Value);

    public static bool operator ==(UserPassword? left, UserPassword? right) =>
        Equals(left, right);

    public static bool operator !=(UserPassword? left, UserPassword? right) =>
        !Equals(left, right);

    private static void ValidateNotEmpty(string normalizedValue)
    {
        if (normalizedValue.Length == 0)
        {
            throw InvalidUserPasswordException.BecauseValueIsEmpty();
        }
    }

    private static void ValidateMinimumLength(string normalizedValue)
    {
        if (normalizedValue.Length < MinimumLength)
        {
            throw InvalidUserPasswordException.BecauseLengthIsTooShort(MinimumLength);
        }
    }
}

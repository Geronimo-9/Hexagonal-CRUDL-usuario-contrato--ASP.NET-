namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserPasswordException : DomainException
{
    private const string MessageEmpty = "The user password must not be empty.";
    private const string MessageTooShort = "The user password must have at least {0} characters.";

    private InvalidUserPasswordException(string message)
        : base(message)
    {
    }

    public static InvalidUserPasswordException BecauseValueIsEmpty()
    {
        return new InvalidUserPasswordException(MessageEmpty);
    }

    public static InvalidUserPasswordException BecauseLengthIsTooShort(int minimumLength)
    {
        return new InvalidUserPasswordException(string.Format(MessageTooShort, minimumLength));
    }
}

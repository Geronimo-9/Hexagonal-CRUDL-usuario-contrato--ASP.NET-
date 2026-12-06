namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserNameException : DomainException
{
    private const string MessageEmpty = "The user name must not be empty.";
    private const string MessageTooShort = "The user name must have at least {0} characters.";

    private InvalidUserNameException(string message)
        : base(message)
    {
    }

    public static InvalidUserNameException BecauseValueIsEmpty()
    {
        return new InvalidUserNameException(MessageEmpty);
    }

    public static InvalidUserNameException BecauseLengthIsTooShort(int minimumLength)
    {
        return new InvalidUserNameException(string.Format(MessageTooShort, minimumLength));
    }
}

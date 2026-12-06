namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserEmailException : DomainException
{
    private const string MessageEmpty = "The user email must not be empty.";
    private const string MessageInvalidFormat = "The user email format is invalid: '{0}'.";

    private InvalidUserEmailException(string message)
        : base(message)
    {
    }

    public static InvalidUserEmailException BecauseValueIsEmpty()
    {
        return new InvalidUserEmailException(MessageEmpty);
    }

    public static InvalidUserEmailException BecauseFormatIsInvalid(string email)
    {
        return new InvalidUserEmailException(string.Format(MessageInvalidFormat, email));
    }
}

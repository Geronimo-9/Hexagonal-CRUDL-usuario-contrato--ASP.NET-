namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserIdException : DomainException
{
    private const string MessageEmpty = "The user id must not be empty.";

    private InvalidUserIdException(string message)
        : base(message)
    {
    }

    public static InvalidUserIdException BecauseValueIsEmpty()
    {
        return new InvalidUserIdException(MessageEmpty);
    }
}

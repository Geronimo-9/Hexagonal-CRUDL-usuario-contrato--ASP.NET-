namespace UsersManagement.Domain.Exceptions;

public sealed class UserAlreadyExistsException : DomainException
{
    private const string MessageEmailExists = "A user with email '{0}' already exists.";

    private UserAlreadyExistsException(string message)
        : base(message)
    {
    }

    public static UserAlreadyExistsException BecauseEmailAlreadyExists(string email)
    {
        return new UserAlreadyExistsException(string.Format(MessageEmailExists, email));
    }
}

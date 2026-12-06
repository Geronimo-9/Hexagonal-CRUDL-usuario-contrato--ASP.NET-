namespace UsersManagement.Domain.Exceptions;

public sealed class UserNotFoundException : DomainException
{
    private const string MessageById = "The user with id '{0}' was not found.";

    private UserNotFoundException(string message)
        : base(message)
    {
    }

    public static UserNotFoundException BecauseIdWasNotFound(string userId)
    {
        return new UserNotFoundException(string.Format(MessageById, userId));
    }
}

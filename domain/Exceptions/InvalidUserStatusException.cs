namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserStatusException : DomainException
{
    private const string MessageInvalid = "The user status '{0}' is not valid.";

    private InvalidUserStatusException(string message)
        : base(message)
    {
    }

    public static InvalidUserStatusException BecauseValueIsInvalid(string? status)
    {
        return new InvalidUserStatusException(string.Format(MessageInvalid, status ?? "null"));
    }
}

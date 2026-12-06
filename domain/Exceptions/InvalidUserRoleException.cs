namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidUserRoleException : DomainException
{
    private const string MessageInvalid = "The user role '{0}' is not valid.";

    private InvalidUserRoleException(string message)
        : base(message)
    {
    }

    public static InvalidUserRoleException BecauseValueIsInvalid(string? role)
    {
        return new InvalidUserRoleException(string.Format(MessageInvalid, role ?? "null"));
    }
}

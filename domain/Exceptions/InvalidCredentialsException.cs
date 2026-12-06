namespace UsersManagement.Domain.Exceptions;

public sealed class InvalidCredentialsException : DomainException
{
    private const string MessageInvalidCredentials = "Correo o contraseña incorrectos.";
    private const string MessageUserNotActive =
        "Tu cuenta no está activa. Contacta al administrador.";

    private InvalidCredentialsException(string message)
        : base(message)
    {
    }

    public static InvalidCredentialsException BecauseCredentialsAreInvalid()
    {
        return new InvalidCredentialsException(MessageInvalidCredentials);
    }

    public static InvalidCredentialsException BecauseUserIsNotActive()
    {
        return new InvalidCredentialsException(MessageUserNotActive);
    }
}

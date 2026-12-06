namespace UsersManagement.Domain.Exceptions;

public sealed class ContratoNotFoundException : DomainException
{
    private const string MessageById = "El contrato con id '{0}' no fue encontrado.";

    private ContratoNotFoundException(string message)
        : base(message)
    {
    }

    public static ContratoNotFoundException BecauseIdWasNotFound(string contratoId)
    {
        return new ContratoNotFoundException(string.Format(MessageById, contratoId));
    }
}

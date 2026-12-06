namespace UsersManagement.Domain.Exceptions;

public sealed class FormatoInvalidoExcepcion : DomainException
{
    private const string FormatoIncorrectoSimple = "El valor '{0}' contiene caracteres inválidos.";
    private const string FormatoIncorrectoCampo =
        "El valor '{0}' del campo '{1}' contiene caracteres o formato inválido.";
    private const string ValorNoPermitidoMessage =
        "El valor '{0}' no es válido para el campo '{1}'.";

    private FormatoInvalidoExcepcion(string message)
        : base(message)
    {
    }

    public static FormatoInvalidoExcepcion FormatoIncorrecto(string invalidValue)
    {
        return new FormatoInvalidoExcepcion(string.Format(FormatoIncorrectoSimple, invalidValue));
    }

    public static FormatoInvalidoExcepcion FormatoIncorrecto(string campo, string invalidValue)
    {
        return new FormatoInvalidoExcepcion(
            string.Format(FormatoIncorrectoCampo, invalidValue, campo));
    }

    public static FormatoInvalidoExcepcion ValorNoPermitido(string campo, string invalidValue)
    {
        return new FormatoInvalidoExcepcion(
            string.Format(ValorNoPermitidoMessage, invalidValue, campo));
    }
}

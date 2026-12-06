namespace UsersManagement.Domain.Exceptions;

public sealed class ParametrosVaciosExcepcion : DomainException
{
    private const string ParametroVacioMessage = "El parámetro '{0}' no puede quedar vacío.";

    private ParametrosVaciosExcepcion(string message)
        : base(message)
    {
    }

    public static ParametrosVaciosExcepcion ParametroVacio(string campo)
    {
        return new ParametrosVaciosExcepcion(string.Format(ParametroVacioMessage, campo));
    }
}

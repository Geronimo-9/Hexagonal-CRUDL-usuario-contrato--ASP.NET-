namespace UsersManagement.Domain.Exceptions;

public sealed class ValoresNulosExcepcion : DomainException
{
    private const string ParametroNuloMessage = "El parámetro '{0}' no puede ser nulo.";

    private ValoresNulosExcepcion(string message)
        : base(message)
    {
    }

    public static ValoresNulosExcepcion ParametroNulo(string campo)
    {
        return new ValoresNulosExcepcion(string.Format(ParametroNuloMessage, campo));
    }
}

namespace UsersManagement.Domain.Exceptions;

public sealed class CantidadRequeridaExcepcion : DomainException
{
    private const string CantidadRequeridaMessage = "La cantidad '{0}' de parámetros debe ser 10.";
    private const string FueraDeRangoMessage =
        "El parámetro '{0}' excede la cantidad de dígitos disponibles.";

    private CantidadRequeridaExcepcion(string mensaje)
        : base(mensaje)
    {
    }

    public static CantidadRequeridaExcepcion CantidadRequerida(string valorInvalido)
    {
        return new CantidadRequeridaExcepcion(string.Format(CantidadRequeridaMessage, valorInvalido));
    }

    public static CantidadRequeridaExcepcion FueraDeRango(string valorInvalido)
    {
        return new CantidadRequeridaExcepcion(string.Format(FueraDeRangoMessage, valorInvalido));
    }
}

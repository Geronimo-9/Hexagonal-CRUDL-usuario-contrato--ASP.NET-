using System.Globalization;

namespace UsersManagement.Domain.Exceptions;

public sealed class ValoresNegativosExcepcion : DomainException
{
    private const string ValoresNegativosMessage =
        "El campo '{0}' no puede ser negativo (recibido: {1}).";

    private ValoresNegativosExcepcion(string message)
        : base(message)
    {
    }

    public static ValoresNegativosExcepcion ValorNegativo(double valor)
    {
        return new ValoresNegativosExcepcion(
            string.Format(CultureInfo.InvariantCulture, ValoresNegativosMessage, "monto", valor));
    }

    public static ValoresNegativosExcepcion ValorNegativo(string campo, object? valor)
    {
        return new ValoresNegativosExcepcion(
            string.Format(CultureInfo.InvariantCulture, ValoresNegativosMessage, campo, valor ?? "null"));
    }
}

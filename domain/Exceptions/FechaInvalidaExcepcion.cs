namespace UsersManagement.Domain.Exceptions;

public sealed class FechaInvalidaExcepcion : DomainException
{
    private const string PlazosInconsistentes =
        "Los plazos presentan inconsistencias. La fecha de fin no puede ser anterior a la fecha de inicio.";
    private const string FirmaPosteriorAFinMessage =
        "La fecha de firma no puede ser posterior a la fecha de finalización del contrato.";
    private const string FormatoFechaMessage =
        "La fecha '{0}' del campo '{1}' no tiene un formato válido (AAAA-MM-DD).";

    private FechaInvalidaExcepcion(string message)
        : base(message)
    {
    }

    public static FechaInvalidaExcepcion FechaInconsistente()
    {
        return new FechaInvalidaExcepcion(PlazosInconsistentes);
    }

    public static FechaInvalidaExcepcion FirmaPosteriorAFin()
    {
        return new FechaInvalidaExcepcion(FirmaPosteriorAFinMessage);
    }

    public static FechaInvalidaExcepcion FormatoFecha(string campo, string valor)
    {
        return new FechaInvalidaExcepcion(string.Format(FormatoFechaMessage, valor, campo));
    }
}

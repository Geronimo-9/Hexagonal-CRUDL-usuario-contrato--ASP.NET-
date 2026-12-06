using System;
using System.Globalization;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record FechaFin
{
    public DateOnly Value { get; }

    public FechaFin(DateOnly? value)
    {
        if (!value.HasValue)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaFin");
        }

        Value = value.Value;
    }

    public static FechaFin FromString(string? rawDate)
    {
        if (rawDate is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaFin");
        }

        if (!DateOnly.TryParseExact(
                rawDate.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            throw FechaInvalidaExcepcion.FormatoFecha("fechaFin", rawDate);
        }

        return new FechaFin(parsed);
    }

    public bool IsBefore(FechaInicio inicio)
    {
        ArgumentNullException.ThrowIfNull(inicio);
        return Value < inicio.Value;
    }

    public override string ToString() => Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

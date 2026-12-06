using System;
using System.Globalization;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record FechaInicio
{
    public DateOnly Value { get; }

    public FechaInicio(DateOnly? value)
    {
        if (!value.HasValue)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaInicio");
        }

        Value = value.Value;
    }

    public static FechaInicio FromString(string? rawDate)
    {
        if (rawDate is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaInicio");
        }

        if (!DateOnly.TryParseExact(
                rawDate.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            throw FechaInvalidaExcepcion.FormatoFecha("fechaInicio", rawDate);
        }

        return new FechaInicio(parsed);
    }

    public override string ToString() => Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

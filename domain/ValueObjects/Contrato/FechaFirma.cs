using System;
using System.Globalization;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record FechaFirma
{
    public DateOnly Value { get; }

    public FechaFirma(DateOnly? value)
    {
        if (!value.HasValue)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaFirma");
        }

        Value = value.Value;
    }

    public static FechaFirma FromString(string? rawDate)
    {
        if (rawDate is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("fechaFirma");
        }

        if (!DateOnly.TryParseExact(
                rawDate.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            throw FechaInvalidaExcepcion.FormatoFecha("fechaFirma", rawDate);
        }

        return new FechaFirma(parsed);
    }

    public override string ToString() => Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}

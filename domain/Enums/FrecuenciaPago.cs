using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.Enums;

public enum FrecuenciaPago
{
    SEMANAL,
    QUINCENAL,
    MENSUAL,
    SEMESTRAL,
    ANUAL
}

public static class FrecuenciaPagoExtensions
{
    public static FrecuenciaPago FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw FormatoInvalidoExcepcion.ValorNoPermitido("frecuenciaPago", value ?? "null");
        }

        var trimmed = value.Trim();
        foreach (var frecuencia in Enum.GetValues<FrecuenciaPago>())
        {
            if (frecuencia.ToString().Equals(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return frecuencia;
            }
        }

        throw FormatoInvalidoExcepcion.ValorNoPermitido("frecuenciaPago", value);
    }
}

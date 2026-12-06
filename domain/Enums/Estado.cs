using System;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.Enums;

public enum Estado
{
    VIGENTE,
    VENCIDO
}

public static class EstadoExtensions
{
    public static Estado FromString(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw FormatoInvalidoExcepcion.ValorNoPermitido("estado", value ?? "null");
        }

        var trimmed = value.Trim();
        foreach (var estado in Enum.GetValues<Estado>())
        {
            if (estado.ToString().Equals(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return estado;
            }
        }

        throw FormatoInvalidoExcepcion.ValorNoPermitido("estado", value);
    }
}

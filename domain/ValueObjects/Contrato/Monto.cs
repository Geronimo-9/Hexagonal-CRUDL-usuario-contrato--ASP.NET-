using System;
using System.Globalization;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record Monto
{
    public decimal Value { get; }

    public Monto(decimal? value)
    {
        if (!value.HasValue)
        {
            throw ValoresNulosExcepcion.ParametroNulo("monto");
        }

        if (value.Value < 0m)
        {
            throw ValoresNegativosExcepcion.ValorNegativo("monto", value.Value);
        }

        Value = Math.Round(value.Value, 2, MidpointRounding.AwayFromZero);
    }

    public static Monto Of(double amount)
    {
        if (double.IsNaN(amount) || double.IsInfinity(amount))
        {
            throw FormatoInvalidoExcepcion.FormatoIncorrecto(
                "monto",
                amount.ToString(CultureInfo.InvariantCulture));
        }

        return new Monto(Convert.ToDecimal(amount));
    }

    public static Monto FromString(string? rawAmount)
    {
        if (rawAmount is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("monto");
        }

        const NumberStyles styles =
            NumberStyles.AllowLeadingSign |
            NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowExponent;

        if (!decimal.TryParse(rawAmount.Trim(), styles, CultureInfo.InvariantCulture, out var parsed))
        {
            throw FormatoInvalidoExcepcion.FormatoIncorrecto("monto", rawAmount);
        }

        return new Monto(parsed);
    }

    public override string ToString() => Value.ToString("F2", CultureInfo.InvariantCulture);
}

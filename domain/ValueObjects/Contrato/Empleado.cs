using System.Text.RegularExpressions;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record Empleado
{
    // Permite letras (con tildes/ñ) y espacios entre nombres/apellidos
    private static readonly Regex EmpleadoPattern = new(
        @"\A[\p{L}][\p{L} ]*\z",
        RegexOptions.Compiled);

    public string Value { get; }

    public Empleado(string? value)
    {
        if (value is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("empleado");
        }

        var normalized = value.Trim();
        if (normalized.Length == 0)
        {
            throw ParametrosVaciosExcepcion.ParametroVacio("empleado");
        }

        if (!EmpleadoPattern.IsMatch(normalized))
        {
            throw FormatoInvalidoExcepcion.FormatoIncorrecto("empleado", normalized);
        }

        Value = normalized;
    }

    public override string ToString() => Value;
}

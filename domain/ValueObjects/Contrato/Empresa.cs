using System.Text.RegularExpressions;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record Empresa
{
    // Permite letras (con tildes/ñ), números, espacios y signos habituales de razón social (. , & -)
    private static readonly Regex EmpresaPattern = new(
        @"\A[\p{L}][\p{L}0-9 .,&-]*\z",
        RegexOptions.Compiled);

    public string Value { get; }

    public Empresa(string? value)
    {
        if (value is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("empresa");
        }

        var normalized = value.Trim();
        if (normalized.Length == 0)
        {
            throw ParametrosVaciosExcepcion.ParametroVacio("empresa");
        }

        if (!EmpresaPattern.IsMatch(normalized))
        {
            throw FormatoInvalidoExcepcion.FormatoIncorrecto("empresa", normalized);
        }

        Value = normalized;
    }

    public override string ToString() => Value;
}

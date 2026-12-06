using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Domain.ValueObjects.Contrato;

public sealed record Funciones
{
    public string Value { get; }

    public Funciones(string? value)
    {
        if (value is null)
        {
            throw ValoresNulosExcepcion.ParametroNulo("funciones");
        }

        var normalized = value.Trim();
        if (normalized.Length == 0)
        {
            throw ParametrosVaciosExcepcion.ParametroVacio("funciones");
        }

        Value = normalized;
    }

    public override string ToString() => Value;
}

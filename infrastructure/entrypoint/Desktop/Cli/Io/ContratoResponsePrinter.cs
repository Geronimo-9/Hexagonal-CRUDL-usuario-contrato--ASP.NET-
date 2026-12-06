using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;

public sealed class ContratoResponsePrinter
{
    private static readonly string Separator = new('-', 52);

    private readonly ConsoleIO _console;

    public ContratoResponsePrinter(ConsoleIO console)
    {
        _console = console;
    }

    public void Print(ContratoResponse response)
    {
        _console.WriteLine(Separator);
        PrintRow("ID", response.Id);
        PrintRow("ID Usuario", response.IdUsuario);
        PrintRow("Empresa", response.Empresa);
        PrintRow("Empleado", response.Empleado);
        PrintRow("Funciones", response.Funciones);
        PrintRow("Monto", response.Monto);
        PrintRow("Frecuencia Pago", response.FrecuenciaPago);
        PrintRow("Fecha Firma", response.FechaFirma.ToString("yyyy-MM-dd"));
        PrintRow("Fecha Inicio", response.FechaInicio.ToString("yyyy-MM-dd"));
        PrintRow("Fecha Fin", response.FechaFin.ToString("yyyy-MM-dd"));
        PrintRow("Estado", response.Estado);
        _console.WriteLine(Separator);
    }

    public void PrintList(IReadOnlyList<ContratoResponse> contratos)
    {
        if (contratos.Count == 0)
        {
            _console.WriteLine("  No contratos found.");
            return;
        }

        _console.WriteLine();
        _console.WriteLine($"  Total: {contratos.Count} contrato(s)");
        foreach (var contrato in contratos)
        {
            Print(contrato);
        }
    }

    private void PrintRow(string label, object? value) =>
        _console.WriteLine($"  {label,-16} : {value}");
}

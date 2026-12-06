using System.Globalization;
using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class CreateContratoHandler : IOperationHandler
{
    private readonly ContratoController _contratoController;
    private readonly ConsoleIO _console;
    private readonly ContratoResponsePrinter _printer;

    public CreateContratoHandler(
        ContratoController contratoController,
        ConsoleIO console,
        ContratoResponsePrinter printer)
    {
        _contratoController = contratoController;
        _console = console;
        _printer = printer;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var idUsuario = _console.ReadRequired("User ID                                             : ");
        var empresa = _console.ReadRequired("Empresa                                             : ");
        var empleado = _console.ReadRequired("Empleado                                            : ");
        var funciones = _console.ReadRequired("Funciones                                           : ");
        var monto = decimal.Parse(
            _console.ReadRequired("Monto                                               : "),
            CultureInfo.InvariantCulture);
        var frecuencia = _console.ReadRequired("Frecuencia (SEMANAL/QUINCENAL/MENSUAL/SEMESTRAL/ANUAL): ");
        var fechaFirma = DateOnly.Parse(
            _console.ReadRequired("Fecha Firma (YYYY-MM-DD)                            : "),
            CultureInfo.InvariantCulture);
        var fechaInicio = DateOnly.Parse(
            _console.ReadRequired("Fecha Inicio (YYYY-MM-DD)                           : "),
            CultureInfo.InvariantCulture);
        var fechaFin = DateOnly.Parse(
            _console.ReadRequired("Fecha Fin (YYYY-MM-DD)                              : "),
            CultureInfo.InvariantCulture);

        try
        {
            var created = await _contratoController.CreateContratoAsync(
                new CreateContratoRequest(
                    idUsuario,
                    empresa,
                    empleado,
                    funciones,
                    monto,
                    frecuencia,
                    fechaFirma,
                    fechaInicio,
                    fechaFin),
                cancellationToken);

            _console.WriteLine("\n  Contrato created successfully.");
            _printer.Print(created);
        }
        catch (UserNotFoundException exception)
        {
            _console.WriteLine($"  Error: {exception.Message}");
        }
    }
}

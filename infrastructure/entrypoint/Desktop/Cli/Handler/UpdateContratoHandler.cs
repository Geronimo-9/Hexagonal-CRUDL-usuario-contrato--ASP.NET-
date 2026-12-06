using System.Globalization;
using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class UpdateContratoHandler : IOperationHandler
{
    private readonly ContratoController _contratoController;
    private readonly ConsoleIO _console;
    private readonly ContratoResponsePrinter _printer;

    public UpdateContratoHandler(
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
        var id = _console.ReadInt("Contrato ID                                         : ");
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
        var estado = _console.ReadRequired("Estado (VIGENTE / VENCIDO)                          : ");

        try
        {
            var updated = await _contratoController.UpdateContratoAsync(
                new UpdateContratoRequest(
                    id,
                    idUsuario,
                    empresa,
                    empleado,
                    funciones,
                    monto,
                    frecuencia,
                    fechaFirma,
                    fechaInicio,
                    fechaFin,
                    estado),
                cancellationToken);

            _console.WriteLine("\n  Contrato updated successfully.");
            _printer.Print(updated);
        }
        catch (DomainException exception) when (exception is ContratoNotFoundException or UserNotFoundException)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

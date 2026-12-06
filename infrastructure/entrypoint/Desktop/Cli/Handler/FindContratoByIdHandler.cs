using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class FindContratoByIdHandler : IOperationHandler
{
    private readonly ContratoController _contratoController;
    private readonly ConsoleIO _console;
    private readonly ContratoResponsePrinter _printer;

    public FindContratoByIdHandler(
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
        var id = _console.ReadInt("Contrato ID: ");
        try
        {
            var contrato = await _contratoController.FindContratoByIdAsync(id, cancellationToken);
            _printer.Print(contrato);
        }
        catch (ContratoNotFoundException exception)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

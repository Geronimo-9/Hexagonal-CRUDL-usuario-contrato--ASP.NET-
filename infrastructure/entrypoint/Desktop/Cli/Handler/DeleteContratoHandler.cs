using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class DeleteContratoHandler : IOperationHandler
{
    private readonly ContratoController _contratoController;
    private readonly ConsoleIO _console;

    public DeleteContratoHandler(
        ContratoController contratoController,
        ConsoleIO console)
    {
        _contratoController = contratoController;
        _console = console;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var id = _console.ReadInt("Contrato ID to delete: ");
        try
        {
            await _contratoController.DeleteContratoAsync(id, cancellationToken);
            _console.WriteLine("  Contrato deleted successfully.");
        }
        catch (ContratoNotFoundException exception)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

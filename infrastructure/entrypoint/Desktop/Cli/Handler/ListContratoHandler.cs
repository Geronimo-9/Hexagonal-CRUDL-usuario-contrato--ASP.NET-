using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class ListContratoHandler : IOperationHandler
{
    private readonly ContratoController _contratoController;
    private readonly ContratoResponsePrinter _printer;

    public ListContratoHandler(
        ContratoController contratoController,
        ContratoResponsePrinter printer)
    {
        _contratoController = contratoController;
        _printer = printer;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var contratos = await _contratoController.ListAllContratosAsync(cancellationToken);
        _printer.PrintList(contratos);
    }
}

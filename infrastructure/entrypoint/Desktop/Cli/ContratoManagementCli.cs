using System.ComponentModel.DataAnnotations;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli;

public sealed class ContratoManagementCli
{
    private const string Banner = """
        ==========================================
            Contratos Management System
        ==========================================
        """;

    private const string MenuBorder = "  ==========================================";

    private readonly ContratoController _contratoController;
    private readonly ConsoleIO _console;

    public ContratoManagementCli(
        ContratoController contratoController,
        ConsoleIO console)
    {
        _contratoController = contratoController;
        _console = console;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _console.WriteLine(Banner);
        var printer = new ContratoResponsePrinter(_console);
        await RunLoopAsync(BuildHandlers(printer), cancellationToken);
    }

    private async Task RunLoopAsync(
        IReadOnlyDictionary<int, IOperationHandler> handlers,
        CancellationToken cancellationToken)
    {
        var running = true;
        while (running && !cancellationToken.IsCancellationRequested)
        {
            PrintMenu();
            var choice = _console.ReadInt("\n  Option: ");
            if (choice == 0)
            {
                _console.WriteLine("\n  Goodbye!\n");
                running = false;
            }
            else if (handlers.TryGetValue(choice, out var handler))
            {
                await ExecuteHandlerAsync(handler, cancellationToken);
            }
            else
            {
                _console.WriteLine("  Invalid option. Please try again.");
            }
        }
    }

    private async Task ExecuteHandlerAsync(
        IOperationHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            await handler.HandleAsync(cancellationToken);
        }
        catch (ValidationException exception)
        {
            _console.WriteLine("  Validation errors:");
            _console.WriteLine($"    - {exception.Message}");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _console.WriteLine($"  Unexpected error: {exception.Message}");
        }
    }

    private Dictionary<int, IOperationHandler> BuildHandlers(ContratoResponsePrinter printer) =>
        new()
        {
            [1] = new ListContratoHandler(_contratoController, printer),
            [2] = new FindContratoByIdHandler(_contratoController, _console, printer),
            [3] = new CreateContratoHandler(_contratoController, _console, printer),
            [4] = new UpdateContratoHandler(_contratoController, _console, printer),
            [5] = new DeleteContratoHandler(_contratoController, _console)
        };

    private void PrintMenu()
    {
        _console.WriteLine();
        _console.WriteLine(MenuBorder);
        _console.WriteLine("    Contratos Menu");
        _console.WriteLine(MenuBorder);
        _console.WriteLine("    [1] List all contratos");
        _console.WriteLine("    [2] Find contrato by ID");
        _console.WriteLine("    [3] Create contrato");
        _console.WriteLine("    [4] Update contrato");
        _console.WriteLine("    [5] Delete contrato");
        _console.WriteLine("    [0] Exit");
        _console.WriteLine(MenuBorder);
    }
}

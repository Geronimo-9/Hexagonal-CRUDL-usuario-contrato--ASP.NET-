using System.ComponentModel.DataAnnotations;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Menu;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli;

public sealed class UserManagementCli
{
    private const string Banner = """
        ==========================================
             Users Management System
        ==========================================
        """;

    private const string MenuBorder = "  ==========================================";

    private readonly UserController _userController;
    private readonly ConsoleIO _console;

    public UserManagementCli(
        UserController userController,
        ConsoleIO console)
    {
        _userController = userController;
        _console = console;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _console.WriteLine(Banner);
        var printer = new UserResponsePrinter(_console);
        await RunLoopAsync(BuildHandlers(printer), cancellationToken);
    }

    private async Task RunLoopAsync(
        IReadOnlyDictionary<MenuOption, IOperationHandler> handlers,
        CancellationToken cancellationToken)
    {
        var running = true;
        while (running && !cancellationToken.IsCancellationRequested)
        {
            PrintMenu();
            var choice = _console.ReadInt("\n  Option: ");
            var option = MenuOptionExtensions.FromNumber(choice);

            if (option is null)
            {
                _console.WriteLine("  Invalid option. Please try again.");
            }
            else if (option == MenuOption.Exit)
            {
                _console.WriteLine("\n  Goodbye!\n");
                running = false;
            }
            else
            {
                await ExecuteHandlerAsync(handlers[option.Value], cancellationToken);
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

    private Dictionary<MenuOption, IOperationHandler> BuildHandlers(UserResponsePrinter printer) =>
        new()
        {
            [MenuOption.ListUsers] = new ListUsersHandler(_userController, printer),
            [MenuOption.FindUser] = new FindUserByIdHandler(_userController, _console, printer),
            [MenuOption.CreateUser] = new CreateUserHandler(_userController, _console, printer),
            [MenuOption.UpdateUser] = new UpdateUserHandler(_userController, _console, printer),
            [MenuOption.DeleteUser] = new DeleteUserHandler(_userController, _console),
            [MenuOption.Login] = new LoginHandler(_userController, _console, printer)
        };

    private void PrintMenu()
    {
        _console.WriteLine();
        _console.WriteLine(MenuBorder);
        _console.WriteLine("    Main Menu");
        _console.WriteLine(MenuBorder);
        foreach (var option in MenuOptionExtensions.OrderedOptions)
        {
            _console.WriteLine($"    [{(int)option}] {option.GetDescription()}");
        }

        _console.WriteLine(MenuBorder);
    }
}

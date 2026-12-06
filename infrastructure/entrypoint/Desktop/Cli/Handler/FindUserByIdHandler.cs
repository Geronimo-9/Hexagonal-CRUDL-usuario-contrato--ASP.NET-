using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class FindUserByIdHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly ConsoleIO _console;
    private readonly UserResponsePrinter _printer;

    public FindUserByIdHandler(
        UserController userController,
        ConsoleIO console,
        UserResponsePrinter printer)
    {
        _userController = userController;
        _console = console;
        _printer = printer;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var id = _console.ReadRequired("User ID: ");
        try
        {
            var user = await _userController.FindUserByIdAsync(id, cancellationToken);
            _printer.Print(user);
        }
        catch (UserNotFoundException exception)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

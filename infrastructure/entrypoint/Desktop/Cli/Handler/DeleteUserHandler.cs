using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class DeleteUserHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly ConsoleIO _console;

    public DeleteUserHandler(
        UserController userController,
        ConsoleIO console)
    {
        _userController = userController;
        _console = console;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var id = _console.ReadRequired("User ID to delete: ");
        try
        {
            await _userController.DeleteUserAsync(id, cancellationToken);
            _console.WriteLine("  User deleted successfully.");
        }
        catch (UserNotFoundException exception)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

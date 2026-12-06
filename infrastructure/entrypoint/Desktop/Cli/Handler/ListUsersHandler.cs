using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class ListUsersHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly UserResponsePrinter _printer;

    public ListUsersHandler(
        UserController userController,
        UserResponsePrinter printer)
    {
        _userController = userController;
        _printer = printer;
    }

    public async Task HandleAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userController.ListAllUsersAsync(cancellationToken);
        _printer.PrintList(users);
    }
}

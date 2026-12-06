using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class UpdateUserHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly ConsoleIO _console;
    private readonly UserResponsePrinter _printer;

    public UpdateUserHandler(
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
        var id = _console.ReadRequired("User ID                                       : ");
        var name = _console.ReadRequired("New name                                      : ");
        var email = _console.ReadRequired("New email                                     : ");
        var password = _console.ReadOptional("New password (leave blank to keep current)    : ");
        var role = _console.ReadRequired("Role   (ADMIN / MEMBER / REVIEWER)            : ");
        var status = _console.ReadRequired("Status (ACTIVE / INACTIVE / PENDING / BLOCKED): ");

        try
        {
            var updated = await _userController.UpdateUserAsync(
                new UpdateUserRequest(
                    id,
                    name,
                    email,
                    string.IsNullOrWhiteSpace(password) ? null : password,
                    role,
                    status),
                cancellationToken);

            _console.WriteLine("\n  User updated successfully.");
            _printer.Print(updated);
        }
        catch (UserNotFoundException exception)
        {
            _console.WriteLine($"  Not found: {exception.Message}");
        }
    }
}

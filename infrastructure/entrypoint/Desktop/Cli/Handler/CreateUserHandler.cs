using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class CreateUserHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly ConsoleIO _console;
    private readonly UserResponsePrinter _printer;

    public CreateUserHandler(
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
        var id = _console.ReadRequired("ID                              : ");
        var name = _console.ReadRequired("Name                            : ");
        var email = _console.ReadRequired("Email                           : ");
        var password = _console.ReadRequired("Password                        : ");
        var role = _console.ReadRequired("Role (ADMIN / MEMBER / REVIEWER): ");

        try
        {
            var created = await _userController.CreateUserAsync(
                new CreateUserRequest(id, name, email, password, role),
                cancellationToken);

            _console.WriteLine("\n  User created successfully.");
            _printer.Print(created);
        }
        catch (UserAlreadyExistsException exception)
        {
            _console.WriteLine($"  Error: {exception.Message}");
        }
    }
}

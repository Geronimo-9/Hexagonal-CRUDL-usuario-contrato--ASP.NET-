using UsersManagement.Domain.Exceptions;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Handler;

public sealed class LoginHandler : IOperationHandler
{
    private readonly UserController _userController;
    private readonly ConsoleIO _console;
    private readonly UserResponsePrinter _printer;

    public LoginHandler(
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
        var email = _console.ReadRequired("Email   : ");
        var password = _console.ReadRequired("Password: ");

        try
        {
            var user = await _userController.LoginAsync(
                new LoginRequest(email, password),
                cancellationToken);

            _console.WriteLine("\n  Login successful. Welcome!");
            _printer.Print(user);
        }
        catch (InvalidCredentialsException exception)
        {
            _console.WriteLine($"  Error: {exception.Message}");
        }
    }
}

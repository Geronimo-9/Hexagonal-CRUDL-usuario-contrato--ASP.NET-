using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Io;

public sealed class UserResponsePrinter
{
    private static readonly string Separator = new('-', 52);

    private readonly ConsoleIO _console;

    public UserResponsePrinter(ConsoleIO console)
    {
        _console = console;
    }

    public void Print(UserResponse response)
    {
        _console.WriteLine(Separator);
        PrintRow("ID", response.Id);
        PrintRow("Name", response.Name);
        PrintRow("Email", response.Email);
        PrintRow("Role", response.Role);
        PrintRow("Status", response.Status);
        _console.WriteLine(Separator);
    }

    public void PrintList(IReadOnlyList<UserResponse> users)
    {
        if (users.Count == 0)
        {
            _console.WriteLine("  No users found.");
            return;
        }

        _console.WriteLine();
        _console.WriteLine($"  Total: {users.Count} user(s)");
        foreach (var user in users)
        {
            Print(user);
        }
    }

    private void PrintRow(string label, object? value) =>
        _console.WriteLine($"  {label,-10} : {value}");
}

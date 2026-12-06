namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Cli.Menu;

public enum MenuOption
{
    ListUsers = 1,
    FindUser = 2,
    CreateUser = 3,
    UpdateUser = 4,
    DeleteUser = 5,
    Login = 6,
    Exit = 0
}

public static class MenuOptionExtensions
{
    public static readonly IReadOnlyList<MenuOption> OrderedOptions =
    [
        MenuOption.ListUsers,
        MenuOption.FindUser,
        MenuOption.CreateUser,
        MenuOption.UpdateUser,
        MenuOption.DeleteUser,
        MenuOption.Login,
        MenuOption.Exit
    ];

    public static string GetDescription(this MenuOption option) => option switch
    {
        MenuOption.ListUsers => "List all users",
        MenuOption.FindUser => "Find user by ID",
        MenuOption.CreateUser => "Create user",
        MenuOption.UpdateUser => "Update user",
        MenuOption.DeleteUser => "Delete user",
        MenuOption.Login => "Login",
        MenuOption.Exit => "Exit",
        _ => option.ToString()
    };

    public static MenuOption? FromNumber(int number) =>
        Enum.IsDefined(typeof(MenuOption), number) ? (MenuOption)number : null;
}

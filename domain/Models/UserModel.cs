using UsersManagement.Domain.Enums;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Domain.Models;

public sealed record UserModel(
    UserId Id,
    UserName Name,
    UserEmail Email,
    UserPassword Password,
    UserRole Role,
    UserStatus Status)
{
    public static UserModel Create(
        UserId id,
        UserName name,
        UserEmail email,
        UserPassword password,
        UserRole role)
    {
        return new UserModel(id, name, email, password, role, UserStatus.PENDING);
    }

    public UserModel Activate()
    {
        return new UserModel(Id, Name, Email, Password, Role, UserStatus.ACTIVE);
    }

    public UserModel Deactivate()
    {
        return new UserModel(Id, Name, Email, Password, Role, UserStatus.INACTIVE);
    }
}

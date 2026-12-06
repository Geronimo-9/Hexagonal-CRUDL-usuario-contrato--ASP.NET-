using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Mapper;

public static class UserDesktopMapper
{
    public static CreateUserCommand ToCreateCommand(CreateUserRequest request) =>
        new(request.Id, request.Name, request.Email, request.Password, request.Role);

    public static UpdateUserCommand ToUpdateCommand(UpdateUserRequest request) =>
        new(request.Id, request.Name, request.Email, request.Password, request.Role, request.Status);

    public static DeleteUserCommand ToDeleteCommand(string id) => new(id);

    public static GetUserByIdQuery ToGetByIdQuery(string id) => new(id);

    public static LoginCommand ToLoginCommand(LoginRequest request) =>
        new(request.Email, request.Password);

    public static UserResponse ToResponse(UserModel user) =>
        new(
            user.Id.Value,
            user.Name.Value,
            user.Email.Value,
            user.Role.ToString(),
            user.Status.ToString());

    public static IReadOnlyList<UserResponse> ToResponseList(IEnumerable<UserModel> users) =>
        users.Select(ToResponse).ToList();
}

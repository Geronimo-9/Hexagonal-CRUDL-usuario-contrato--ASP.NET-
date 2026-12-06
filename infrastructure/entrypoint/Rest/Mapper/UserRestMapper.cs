using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Mapper;

public static class UserRestMapper
{
    public static CreateUserCommand ToCreateCommand(CreateUserRestRequest request) =>
        new(request.Id, request.Name, request.Email, request.Password, request.Role);

    public static UpdateUserCommand ToUpdateCommand(string id, UpdateUserRestRequest request) =>
        new(id, request.Name, request.Email, request.Password, request.Role, request.Status);

    public static GetUserByIdQuery ToGetByIdQuery(string id) => new(id);

    public static DeleteUserCommand ToDeleteCommand(string id) => new(id);

    public static UserRestResponse ToResponse(UserModel user) =>
        new(
            user.Id.Value,
            user.Name.Value,
            user.Email.Value,
            user.Role.ToString(),
            user.Status.ToString());

    public static IReadOnlyList<UserRestResponse> ToResponseList(IEnumerable<UserModel> users) =>
        users.Select(ToResponse).ToList();
}

using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface IGetUserByIdUseCase
{
    UserModel Execute(GetUserByIdQuery query);
}

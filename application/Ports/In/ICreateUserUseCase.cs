using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface ICreateUserUseCase
{
    UserModel Execute(CreateUserCommand command);
}

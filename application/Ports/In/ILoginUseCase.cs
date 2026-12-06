using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface ILoginUseCase
{
    UserModel Execute(LoginCommand command);
}

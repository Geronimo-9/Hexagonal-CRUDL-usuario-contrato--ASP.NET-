using UsersManagement.Application.Services.Dto.Commands;

namespace UsersManagement.Application.Ports.In;

public interface IDeleteUserUseCase
{
    void Execute(DeleteUserCommand command);
}

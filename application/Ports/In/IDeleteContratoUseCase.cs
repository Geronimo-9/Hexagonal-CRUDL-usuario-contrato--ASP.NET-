using UsersManagement.Application.Services.Dto.Commands;

namespace UsersManagement.Application.Ports.In;

public interface IDeleteContratoUseCase
{
    void Execute(DeleteContratoCommand command);
}

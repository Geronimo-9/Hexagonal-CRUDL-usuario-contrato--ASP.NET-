using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface IUpdateContratoUseCase
{
    Contrato Execute(UpdateContratoCommand command);
}

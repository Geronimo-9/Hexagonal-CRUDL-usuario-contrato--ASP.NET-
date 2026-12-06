using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface IGetContratoByIdUseCase
{
    Contrato Execute(GetContratoByIdQuery query);
}

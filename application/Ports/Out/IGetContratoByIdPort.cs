using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IGetContratoByIdPort
{
    Contrato? GetById(int contratoId);
}

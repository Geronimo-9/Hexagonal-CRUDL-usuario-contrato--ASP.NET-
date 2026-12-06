using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IUpdateContratoPort
{
    Contrato Update(Contrato contrato);
}

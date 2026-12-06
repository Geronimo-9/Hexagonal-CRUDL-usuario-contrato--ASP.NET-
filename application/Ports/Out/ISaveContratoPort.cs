using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface ISaveContratoPort
{
    Contrato Save(Contrato contrato);
}

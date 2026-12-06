using System.Collections.Generic;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IGetAllContratoPort
{
    IReadOnlyList<Contrato> GetAll();
}

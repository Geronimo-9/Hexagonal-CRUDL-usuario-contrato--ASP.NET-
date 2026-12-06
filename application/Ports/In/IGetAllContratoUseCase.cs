using System.Collections.Generic;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public interface IGetAllContratoUseCase
{
    IReadOnlyList<Contrato> Execute();
}

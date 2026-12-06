using System;
using System.Collections.Generic;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Services;

public sealed class GetAllContratoService : IGetAllContratoUseCase
{
    private readonly IGetAllContratoPort _getAllContratoPort;

    public GetAllContratoService(IGetAllContratoPort getAllContratoPort)
    {
        _getAllContratoPort = getAllContratoPort ?? throw new ArgumentNullException(nameof(getAllContratoPort));
    }

    public IReadOnlyList<Contrato> Execute()
    {
        return _getAllContratoPort.GetAll();
    }
}

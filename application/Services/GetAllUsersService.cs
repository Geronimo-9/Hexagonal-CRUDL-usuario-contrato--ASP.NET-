using System;
using System.Collections.Generic;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Services;

public sealed class GetAllUsersService : IGetAllUsersUseCase
{
    private readonly IGetAllUsersPort _getAllUsersPort;

    public GetAllUsersService(IGetAllUsersPort getAllUsersPort)
    {
        _getAllUsersPort = getAllUsersPort ?? throw new ArgumentNullException(nameof(getAllUsersPort));
    }

    public IReadOnlyList<UserModel> Execute()
    {
        return _getAllUsersPort.GetAll();
    }
}

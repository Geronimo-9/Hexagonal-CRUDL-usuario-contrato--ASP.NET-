using System;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Application.Services.Mappers;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Services;

public sealed class GetUserByIdService : IGetUserByIdUseCase
{
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly IObjectValidator _validator;

    public GetUserByIdService(
        IGetUserByIdPort getUserByIdPort,
        IObjectValidator validator)
    {
        _getUserByIdPort = getUserByIdPort ?? throw new ArgumentNullException(nameof(getUserByIdPort));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public UserModel Execute(GetUserByIdQuery query)
    {
        ValidateQuery(query);

        var userId = UserApplicationMapper.FromGetUserByIdQueryToUserId(query);
        return _getUserByIdPort.GetById(userId)
            ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }

    private void ValidateQuery(GetUserByIdQuery query)
    {
        _validator.ValidateAndThrow(query);
    }
}

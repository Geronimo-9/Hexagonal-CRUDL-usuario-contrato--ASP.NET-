using System;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Mappers;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services;

public sealed class DeleteUserService : IDeleteUserUseCase
{
    private readonly IDeleteUserPort _deleteUserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly IObjectValidator _validator;

    public DeleteUserService(
        IDeleteUserPort deleteUserPort,
        IGetUserByIdPort getUserByIdPort,
        IObjectValidator validator)
    {
        _deleteUserPort = deleteUserPort ?? throw new ArgumentNullException(nameof(deleteUserPort));
        _getUserByIdPort = getUserByIdPort ?? throw new ArgumentNullException(nameof(getUserByIdPort));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public void Execute(DeleteUserCommand command)
    {
        ValidateCommand(command);

        var userId = UserApplicationMapper.FromDeleteCommandToUserId(command);
        EnsureUserExists(userId);
        _deleteUserPort.Delete(userId);
    }

    private void ValidateCommand(DeleteUserCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private void EnsureUserExists(UserId userId)
    {
        _ = _getUserByIdPort.GetById(userId)
            ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }
}

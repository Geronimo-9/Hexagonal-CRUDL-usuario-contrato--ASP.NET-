using System;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Mappers;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services;

public sealed class UpdateUserService : IUpdateUserUseCase
{
    private readonly IUpdateUserPort _updateUserPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly IGetUserByEmailPort _getUserByEmailPort;
    private readonly EmailNotificationService _emailNotificationService;
    private readonly IObjectValidator _validator;

    public UpdateUserService(
        IUpdateUserPort updateUserPort,
        IGetUserByIdPort getUserByIdPort,
        IGetUserByEmailPort getUserByEmailPort,
        EmailNotificationService emailNotificationService,
        IObjectValidator validator)
    {
        _updateUserPort = updateUserPort ?? throw new ArgumentNullException(nameof(updateUserPort));
        _getUserByIdPort = getUserByIdPort ?? throw new ArgumentNullException(nameof(getUserByIdPort));
        _getUserByEmailPort = getUserByEmailPort ?? throw new ArgumentNullException(nameof(getUserByEmailPort));
        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public UserModel Execute(UpdateUserCommand command)
    {
        ValidateCommand(command);

        var userId = new UserId(command.Id);
        var current = FindExistingUserOrFail(userId);
        var newEmail = new UserEmail(command.Email);

        EnsureEmailIsNotTakenByAnotherUser(newEmail, userId);

        var userToUpdate = UserApplicationMapper.FromUpdateCommandToModel(command, current.Password);
        var updatedUser = _updateUserPort.Update(userToUpdate);

        _emailNotificationService.NotifyUserUpdated(updatedUser);

        return updatedUser;
    }

    private void ValidateCommand(UpdateUserCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private UserModel FindExistingUserOrFail(UserId userId)
    {
        return _getUserByIdPort.GetById(userId)
            ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }

    private void EnsureEmailIsNotTakenByAnotherUser(UserEmail newEmail, UserId ownerId)
    {
        var found = _getUserByEmailPort.GetByEmail(newEmail);
        if (found is not null && !found.Id.Equals(ownerId))
        {
            throw UserAlreadyExistsException.BecauseEmailAlreadyExists(newEmail.Value);
        }
    }
}

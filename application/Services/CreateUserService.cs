using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Mappers;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services;

public sealed class CreateUserService : ICreateUserUseCase
{
    private readonly ISaveUserPort _saveUserPort;
    private readonly IGetUserByEmailPort _getUserByEmailPort;
    private readonly EmailNotificationService _emailNotificationService;
    private readonly IObjectValidator _validator;
    private readonly ILogger<CreateUserService> _logger;

    public CreateUserService(
        ISaveUserPort saveUserPort,
        IGetUserByEmailPort getUserByEmailPort,
        EmailNotificationService emailNotificationService,
        IObjectValidator validator,
        ILogger<CreateUserService>? logger = null)
    {
        _saveUserPort = saveUserPort ?? throw new ArgumentNullException(nameof(saveUserPort));
        _getUserByEmailPort = getUserByEmailPort ?? throw new ArgumentNullException(nameof(getUserByEmailPort));
        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _logger = logger ?? NullLogger<CreateUserService>.Instance;
    }

    public UserModel Execute(CreateUserCommand command)
    {
        ValidateCommand(command);

        var email = new UserEmail(command.Email);
        EnsureEmailIsNotTaken(email);

        var userToSave = UserApplicationMapper.FromCreateCommandToModel(command);
        var savedUser = _saveUserPort.Save(userToSave);

        _emailNotificationService.NotifyUserCreated(savedUser, command.Password);

        return savedUser;
    }

    private void ValidateCommand(CreateUserCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private void EnsureEmailIsNotTaken(UserEmail email)
    {
        if (_getUserByEmailPort.GetByEmail(email) is not null)
        {
            throw UserAlreadyExistsException.BecauseEmailAlreadyExists(email.Value);
        }
    }
}

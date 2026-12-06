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

public sealed class CreateContratoService : ICreateContratoUseCase
{
    private readonly ISaveContratoPort _saveContratoPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly EmailNotificationService _emailNotificationService;
    private readonly IObjectValidator _validator;
    private readonly ILogger<CreateContratoService> _logger;

    public CreateContratoService(
        ISaveContratoPort saveContratoPort,
        IGetUserByIdPort getUserByIdPort,
        EmailNotificationService emailNotificationService,
        IObjectValidator validator,
        ILogger<CreateContratoService>? logger = null)
    {
        _saveContratoPort = saveContratoPort ?? throw new ArgumentNullException(nameof(saveContratoPort));
        _getUserByIdPort = getUserByIdPort ?? throw new ArgumentNullException(nameof(getUserByIdPort));
        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _logger = logger ?? NullLogger<CreateContratoService>.Instance;
    }

    public Contrato Execute(CreateContratoCommand command)
    {
        ValidateCommand(command);

        var userId = new UserId(command.IdUsuario);
        var user = FindExistingUserOrFail(userId);

        var contratoToSave = ContratoApplicationMapper.FromCreateCommandToModel(command);
        var savedContrato = _saveContratoPort.Save(contratoToSave);

        _emailNotificationService.NotifyContratoCreated(savedContrato, user);

        return savedContrato;
    }

    private void ValidateCommand(CreateContratoCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private UserModel FindExistingUserOrFail(UserId userId)
    {
        return _getUserByIdPort.GetById(userId)
            ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }
}

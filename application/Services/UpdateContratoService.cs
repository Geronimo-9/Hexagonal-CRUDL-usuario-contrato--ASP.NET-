using System;
using System.Globalization;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Mappers;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services;

public sealed class UpdateContratoService : IUpdateContratoUseCase
{
    private readonly IUpdateContratoPort _updateContratoPort;
    private readonly IGetContratoByIdPort _getContratoByIdPort;
    private readonly IGetUserByIdPort _getUserByIdPort;
    private readonly EmailNotificationService _emailNotificationService;
    private readonly IObjectValidator _validator;

    public UpdateContratoService(
        IUpdateContratoPort updateContratoPort,
        IGetContratoByIdPort getContratoByIdPort,
        IGetUserByIdPort getUserByIdPort,
        EmailNotificationService emailNotificationService,
        IObjectValidator validator)
    {
        _updateContratoPort = updateContratoPort ?? throw new ArgumentNullException(nameof(updateContratoPort));
        _getContratoByIdPort = getContratoByIdPort ?? throw new ArgumentNullException(nameof(getContratoByIdPort));
        _getUserByIdPort = getUserByIdPort ?? throw new ArgumentNullException(nameof(getUserByIdPort));
        _emailNotificationService = emailNotificationService ?? throw new ArgumentNullException(nameof(emailNotificationService));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public Contrato Execute(UpdateContratoCommand command)
    {
        ValidateCommand(command);

        EnsureContratoExists(command.Id!.Value);
        var userId = new UserId(command.IdUsuario);
        var user = FindExistingUserOrFail(userId);

        var contratoToUpdate = ContratoApplicationMapper.FromUpdateCommandToModel(command);
        var updatedContrato = _updateContratoPort.Update(contratoToUpdate);

        _emailNotificationService.NotifyContratoUpdated(updatedContrato, user);

        return updatedContrato;
    }

    private void ValidateCommand(UpdateContratoCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private void EnsureContratoExists(int contratoId)
    {
        _ = _getContratoByIdPort.GetById(contratoId)
            ?? throw ContratoNotFoundException.BecauseIdWasNotFound(
                contratoId.ToString(CultureInfo.InvariantCulture));
    }

    private UserModel FindExistingUserOrFail(UserId userId)
    {
        return _getUserByIdPort.GetById(userId)
            ?? throw UserNotFoundException.BecauseIdWasNotFound(userId.Value);
    }
}

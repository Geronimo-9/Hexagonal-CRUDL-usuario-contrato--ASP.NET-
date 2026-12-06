using System;
using System.Globalization;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;

namespace UsersManagement.Application.Services;

public sealed class DeleteContratoService : IDeleteContratoUseCase
{
    private readonly IDeleteContratoPort _deleteContratoPort;
    private readonly IGetContratoByIdPort _getContratoByIdPort;
    private readonly IObjectValidator _validator;

    public DeleteContratoService(
        IDeleteContratoPort deleteContratoPort,
        IGetContratoByIdPort getContratoByIdPort,
        IObjectValidator validator)
    {
        _deleteContratoPort = deleteContratoPort ?? throw new ArgumentNullException(nameof(deleteContratoPort));
        _getContratoByIdPort = getContratoByIdPort ?? throw new ArgumentNullException(nameof(getContratoByIdPort));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public void Execute(DeleteContratoCommand command)
    {
        ValidateCommand(command);

        var contratoId = command.Id!.Value;
        EnsureContratoExists(contratoId);
        _deleteContratoPort.Delete(contratoId);
    }

    private void ValidateCommand(DeleteContratoCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private void EnsureContratoExists(int contratoId)
    {
        _ = _getContratoByIdPort.GetById(contratoId)
            ?? throw ContratoNotFoundException.BecauseIdWasNotFound(
                contratoId.ToString(CultureInfo.InvariantCulture));
    }
}

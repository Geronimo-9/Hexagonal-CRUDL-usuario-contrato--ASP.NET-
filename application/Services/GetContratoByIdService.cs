using System;
using System.Globalization;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Services;

public sealed class GetContratoByIdService : IGetContratoByIdUseCase
{
    private readonly IGetContratoByIdPort _getContratoByIdPort;
    private readonly IObjectValidator _validator;

    public GetContratoByIdService(
        IGetContratoByIdPort getContratoByIdPort,
        IObjectValidator validator)
    {
        _getContratoByIdPort = getContratoByIdPort ?? throw new ArgumentNullException(nameof(getContratoByIdPort));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public Contrato Execute(GetContratoByIdQuery query)
    {
        ValidateQuery(query);

        var contratoId = query.Id!.Value;
        return _getContratoByIdPort.GetById(contratoId)
            ?? throw ContratoNotFoundException.BecauseIdWasNotFound(
                contratoId.ToString(CultureInfo.InvariantCulture));
    }

    private void ValidateQuery(GetContratoByIdQuery query)
    {
        _validator.ValidateAndThrow(query);
    }
}

using System;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;
using UsersManagement.Domain.ValueObjects.Contrato;

namespace UsersManagement.Application.Services.Mappers;

public static class ContratoApplicationMapper
{
    public static Contrato FromCreateCommandToModel(CreateContratoCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return Contrato.Crear(
            new UserId(command.IdUsuario),
            new Empresa(command.Empresa),
            new Empleado(command.Empleado),
            new Funciones(command.Funciones),
            new Monto(command.Monto),
            FrecuenciaPagoExtensions.FromString(command.FrecuenciaPago),
            new FechaFirma(command.FechaFirma),
            new FechaInicio(command.FechaInicio),
            new FechaFin(command.FechaFin));
    }

    public static Contrato FromUpdateCommandToModel(UpdateContratoCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return new Contrato(
            command.Id,
            new UserId(command.IdUsuario),
            new Empresa(command.Empresa),
            new Empleado(command.Empleado),
            new Funciones(command.Funciones),
            new Monto(command.Monto),
            FrecuenciaPagoExtensions.FromString(command.FrecuenciaPago),
            new FechaFirma(command.FechaFirma),
            new FechaInicio(command.FechaInicio),
            new FechaFin(command.FechaFin),
            EstadoExtensions.FromString(command.Estado));
    }
}

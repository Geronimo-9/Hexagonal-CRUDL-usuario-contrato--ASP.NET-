using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Mapper;

public static class ContratoDesktopMapper
{
    public static CreateContratoCommand ToCreateCommand(CreateContratoRequest request) =>
        new(
            request.IdUsuario,
            request.Empresa,
            request.Empleado,
            request.Funciones,
            request.Monto,
            request.FrecuenciaPago,
            request.FechaFirma,
            request.FechaInicio,
            request.FechaFin);

    public static UpdateContratoCommand ToUpdateCommand(UpdateContratoRequest request) =>
        new(
            request.Id,
            request.IdUsuario,
            request.Empresa,
            request.Empleado,
            request.Funciones,
            request.Monto,
            request.FrecuenciaPago,
            request.FechaFirma,
            request.FechaInicio,
            request.FechaFin,
            request.Estado);

    public static DeleteContratoCommand ToDeleteCommand(int id) => new(id);

    public static GetContratoByIdQuery ToGetByIdQuery(int id) => new(id);

    public static ContratoResponse ToResponse(Contrato contrato) =>
        new(
            contrato.Id,
            contrato.IdUsuario.Value,
            contrato.Empresa.Value,
            contrato.Empleado.Value,
            contrato.Funciones.Value,
            contrato.Monto.Value,
            contrato.FrecuenciaPago.ToString(),
            contrato.FechaFirma.Value,
            contrato.FechaInicio.Value,
            contrato.FechaFin.Value,
            contrato.Estado.ToString());

    public static IReadOnlyList<ContratoResponse> ToResponseList(IEnumerable<Contrato> contratos) =>
        contratos.Select(ToResponse).ToList();
}

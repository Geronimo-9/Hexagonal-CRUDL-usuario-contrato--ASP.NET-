using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Mapper;

public static class ContratoRestMapper
{
    public static CreateContratoCommand ToCreateCommand(CreateContratoRestRequest request) =>
        new(
            request.IdUsuario,
            request.Empresa,
            request.Empleado,
            request.Funciones,
            request.Monto!.Value,
            request.FrecuenciaPago,
            request.FechaFirma!.Value,
            request.FechaInicio!.Value,
            request.FechaFin!.Value);

    public static UpdateContratoCommand ToUpdateCommand(int id, UpdateContratoRestRequest request) =>
        new(
            id,
            request.IdUsuario,
            request.Empresa,
            request.Empleado,
            request.Funciones,
            request.Monto!.Value,
            request.FrecuenciaPago,
            request.FechaFirma!.Value,
            request.FechaInicio!.Value,
            request.FechaFin!.Value,
            request.Estado);

    public static GetContratoByIdQuery ToGetByIdQuery(int id) => new(id);

    public static DeleteContratoCommand ToDeleteCommand(int id) => new(id);

    public static ContratoRestResponse ToResponse(Contrato contrato) =>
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

    public static IReadOnlyList<ContratoRestResponse> ToResponseList(IEnumerable<Contrato> contratos) =>
        contratos.Select(ToResponse).ToList();
}

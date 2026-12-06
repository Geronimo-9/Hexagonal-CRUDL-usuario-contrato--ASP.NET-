namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Response;

public sealed record ContratoRestResponse(
    int? Id,
    string IdUsuario,
    string Empresa,
    string Empleado,
    string Funciones,
    decimal Monto,
    string FrecuenciaPago,
    DateOnly FechaFirma,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string Estado);

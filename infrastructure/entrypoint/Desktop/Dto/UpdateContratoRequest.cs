namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;

public sealed record UpdateContratoRequest(
    int Id,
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

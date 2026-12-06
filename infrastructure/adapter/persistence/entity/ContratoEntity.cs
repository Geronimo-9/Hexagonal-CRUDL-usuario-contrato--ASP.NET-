namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Entity;

public sealed record ContratoEntity(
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
    string Estado,
    string? CreatedAt,
    string? UpdatedAt);

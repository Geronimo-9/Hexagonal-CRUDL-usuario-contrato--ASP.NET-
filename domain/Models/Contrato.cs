using System;
using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.ValueObjects;
using UsersManagement.Domain.ValueObjects.Contrato;

namespace UsersManagement.Domain.Models;

public sealed record Contrato
{
    /// <summary>Auto-incrementable en BD (null antes de persistir).</summary>
    public int? Id { get; }
    public UserId IdUsuario { get; }
    public Empresa Empresa { get; }
    public Empleado Empleado { get; }
    public Funciones Funciones { get; }
    public Monto Monto { get; }
    public FrecuenciaPago FrecuenciaPago { get; }
    public FechaFirma FechaFirma { get; }
    public FechaInicio FechaInicio { get; }
    public FechaFin FechaFin { get; }
    public Estado Estado { get; }

    public Contrato(
        int? id,
        UserId idUsuario,
        Empresa empresa,
        Empleado empleado,
        Funciones funciones,
        Monto monto,
        FrecuenciaPago? frecuenciaPago,
        FechaFirma fechaFirma,
        FechaInicio fechaInicio,
        FechaFin fechaFin,
        Estado? estado)
    {
        Id = id;
        IdUsuario = RequireNonNull(idUsuario, "idUsuario");
        Empresa = RequireNonNull(empresa, "empresa");
        Empleado = RequireNonNull(empleado, "empleado");
        Funciones = RequireNonNull(funciones, "funciones");
        Monto = RequireNonNull(monto, "monto");
        FrecuenciaPago = RequireNonNullValue(frecuenciaPago, "frecuenciaPago");
        FechaFirma = RequireNonNull(fechaFirma, "fechaFirma");
        FechaInicio = RequireNonNull(fechaInicio, "fechaInicio");
        FechaFin = RequireNonNull(fechaFin, "fechaFin");
        Estado = RequireNonNullValue(estado, "estado");

        ValidarPlazos(FechaFirma, FechaInicio, FechaFin);
    }

    public static Contrato Crear(
        UserId idUsuario,
        Empresa empresa,
        Empleado empleado,
        Funciones funciones,
        Monto monto,
        FrecuenciaPago? frecuenciaPago,
        FechaFirma fechaFirma,
        FechaInicio fechaInicio,
        FechaFin fechaFin)
    {
        var validFechaFin = RequireNonNull(fechaFin, "fechaFin");
        var estadoInicial = validFechaFin.Value < DateOnly.FromDateTime(DateTime.Today)
            ? Estado.VENCIDO
            : Estado.VIGENTE;

        return new Contrato(
            null,
            idUsuario,
            empresa,
            empleado,
            funciones,
            monto,
            frecuenciaPago,
            fechaFirma,
            fechaInicio,
            validFechaFin,
            estadoInicial);
    }

    public Contrato MarcarComoVencido()
    {
        return new Contrato(
            Id,
            IdUsuario,
            Empresa,
            Empleado,
            Funciones,
            Monto,
            FrecuenciaPago,
            FechaFirma,
            FechaInicio,
            FechaFin,
            Estado.VENCIDO);
    }

    public Contrato MarcarComoVigente()
    {
        return new Contrato(
            Id,
            IdUsuario,
            Empresa,
            Empleado,
            Funciones,
            Monto,
            FrecuenciaPago,
            FechaFirma,
            FechaInicio,
            FechaFin,
            Estado.VIGENTE);
    }

    private static void ValidarPlazos(FechaFirma fechaFirma, FechaInicio fechaInicio, FechaFin fechaFin)
    {
        if (fechaFin.IsBefore(fechaInicio))
        {
            throw FechaInvalidaExcepcion.FechaInconsistente();
        }

        if (fechaFirma.Value > fechaFin.Value)
        {
            throw FechaInvalidaExcepcion.FirmaPosteriorAFin();
        }
    }

    private static T RequireNonNull<T>(T? value, string fieldName) where T : class
    {
        return value ?? throw ValoresNulosExcepcion.ParametroNulo(fieldName);
    }

    private static T RequireNonNullValue<T>(T? value, string fieldName) where T : struct
    {
        return value ?? throw ValoresNulosExcepcion.ParametroNulo(fieldName);
    }
}

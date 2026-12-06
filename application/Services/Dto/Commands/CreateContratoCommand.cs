using System;
using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Commands;

public sealed record CreateContratoCommand(
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "idUsuario must not be blank")]
    string IdUsuario,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "empresa must not be blank")]
    string Empresa,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "empleado must not be blank")]
    string Empleado,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "funciones must not be blank")]
    string Funciones,
    [property: Required(ErrorMessage = "monto must not be null")]
    [property: Range(
        typeof(decimal),
        "0",
        "79228162514264337593543950335",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "monto must be >= 0")]
    decimal? Monto,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "frecuenciaPago must not be blank")]
    string FrecuenciaPago,
    [property: Required(ErrorMessage = "fechaFirma must not be null")]
    DateOnly? FechaFirma,
    [property: Required(ErrorMessage = "fechaInicio must not be null")]
    DateOnly? FechaInicio,
    [property: Required(ErrorMessage = "fechaFin must not be null")]
    DateOnly? FechaFin);

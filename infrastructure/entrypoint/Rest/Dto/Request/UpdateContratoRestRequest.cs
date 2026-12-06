using System.ComponentModel.DataAnnotations;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;

public sealed class UpdateContratoRestRequest
{
    [Required(ErrorMessage = "idUsuario must not be blank")]
    public string IdUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "empresa must not be blank")]
    public string Empresa { get; set; } = string.Empty;

    [Required(ErrorMessage = "empleado must not be blank")]
    public string Empleado { get; set; } = string.Empty;

    [Required(ErrorMessage = "funciones must not be blank")]
    public string Funciones { get; set; } = string.Empty;

    [Required(ErrorMessage = "monto must not be null")]
    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "monto must be >= 0")]
    public decimal? Monto { get; set; }

    [Required(ErrorMessage = "frecuenciaPago must not be blank")]
    public string FrecuenciaPago { get; set; } = string.Empty;

    [Required(ErrorMessage = "fechaFirma must not be null")]
    public DateOnly? FechaFirma { get; set; }

    [Required(ErrorMessage = "fechaInicio must not be null")]
    public DateOnly? FechaInicio { get; set; }

    [Required(ErrorMessage = "fechaFin must not be null")]
    public DateOnly? FechaFin { get; set; }

    [Required(ErrorMessage = "estado must not be blank")]
    public string Estado { get; set; } = string.Empty;
}

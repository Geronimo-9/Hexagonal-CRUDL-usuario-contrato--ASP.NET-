using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Commands;

public sealed record DeleteContratoCommand(
    [property: Required(ErrorMessage = "id must not be null")]
    [property: Range(1, int.MaxValue, ErrorMessage = "id must be positive")]
    int? Id);

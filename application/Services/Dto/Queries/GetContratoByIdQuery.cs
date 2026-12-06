using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Queries;

public sealed record GetContratoByIdQuery(
    [property: Required(ErrorMessage = "id must not be null")]
    [property: Range(1, int.MaxValue, ErrorMessage = "id must be positive")]
    int? Id);

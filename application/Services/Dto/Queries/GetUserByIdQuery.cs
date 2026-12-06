using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Queries;

public sealed record GetUserByIdQuery(
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "id must not be blank")]
    string Id);

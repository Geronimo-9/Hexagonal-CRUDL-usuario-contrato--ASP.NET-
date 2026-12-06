using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Commands;

public sealed record CreateUserCommand(
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "id must not be blank")]
    string Id,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "name must not be blank")]
    [property: MinLength(3, ErrorMessage = "name must have at least 3 characters")]
    string Name,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "email must not be blank")]
    [property: EmailAddress(ErrorMessage = "email must be a valid email address")]
    string Email,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "password must not be blank")]
    [property: MinLength(8, ErrorMessage = "password must have at least 8 characters")]
    string Password,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "role must not be blank")]
    string Role);

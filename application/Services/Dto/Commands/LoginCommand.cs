using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Commands;

public sealed record LoginCommand(
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "email must not be blank")]
    [property: EmailAddress(ErrorMessage = "email must be a valid email address")]
    string Email,
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "password must not be blank")]
    [property: MinLength(8, ErrorMessage = "password must have at least 8 characters")]
    string Password);

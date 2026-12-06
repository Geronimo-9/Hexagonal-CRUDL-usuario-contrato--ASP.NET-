using System.ComponentModel.DataAnnotations;

namespace UsersManagement.Application.Services.Dto.Commands;

public sealed record DeleteUserCommand(
    [property: Required(AllowEmptyStrings = false, ErrorMessage = "id must not be blank")]
    string Id);

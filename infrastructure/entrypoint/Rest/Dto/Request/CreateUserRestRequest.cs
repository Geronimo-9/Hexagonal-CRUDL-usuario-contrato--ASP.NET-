using System.ComponentModel.DataAnnotations;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;

public sealed class CreateUserRestRequest
{
    [Required(ErrorMessage = "id must not be blank")]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "name must not be blank")]
    [MinLength(3, ErrorMessage = "name must have at least 3 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "email must not be blank")]
    [EmailAddress(ErrorMessage = "email must be a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "password must not be blank")]
    [MinLength(8, ErrorMessage = "password must have at least 8 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "role must not be blank")]
    public string Role { get; set; } = string.Empty;
}

using System.ComponentModel.DataAnnotations;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;

public sealed class UpdateUserRestRequest
{
    [Required(ErrorMessage = "name must not be blank")]
    [MinLength(3, ErrorMessage = "name must have at least 3 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "email must not be blank")]
    [EmailAddress(ErrorMessage = "email must be a valid email address")]
    public string Email { get; set; } = string.Empty;

    public string? Password { get; set; }

    [Required(ErrorMessage = "role must not be blank")]
    public string Role { get; set; } = string.Empty;

    [Required(ErrorMessage = "status must not be blank")]
    public string Status { get; set; } = string.Empty;
}

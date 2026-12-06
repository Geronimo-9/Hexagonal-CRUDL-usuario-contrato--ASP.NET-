using System.ComponentModel.DataAnnotations;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Rest.Dto.Request;

public sealed class LoginRestRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

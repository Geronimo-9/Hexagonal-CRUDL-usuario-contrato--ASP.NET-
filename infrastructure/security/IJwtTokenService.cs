using UsersManagement.Domain.Models;
using Microsoft.IdentityModel.Tokens;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public interface IJwtTokenService
{
    long ExpirationSeconds { get; }

    string Generate(UserModel user);

    JwtPrincipal Parse(string token);

    TokenValidationParameters CreateTokenValidationParameters();
}

using UsersManagement.Domain.Enums;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public sealed record JwtPrincipal(string UserId, UserRole Role);

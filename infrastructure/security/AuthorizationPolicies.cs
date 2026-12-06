namespace Jcaa.UsersManagement.Infrastructure.Security;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string AdminOrReviewer = "AdminOrReviewer";
}

public static class SecurityRoles
{
    public const string Admin = "ADMIN";
    public const string Reviewer = "REVIEWER";
    public const string Member = "MEMBER";
}

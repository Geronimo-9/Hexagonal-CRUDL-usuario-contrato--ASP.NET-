using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Jcaa.UsersManagement.Infrastructure.Security;

public sealed class JwtTokenService : IJwtTokenService
{
    public const string RoleClaim = "role";

    private readonly SymmetricSecurityKey _signingKey;
    private readonly string _signingAlgorithm;
    private readonly TimeProvider _timeProvider;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public long ExpirationSeconds { get; }

    public JwtTokenService(IOptions<JwtProperties> options, TimeProvider? timeProvider = null)
        : this(options.Value, timeProvider)
    {
    }

    public JwtTokenService(JwtProperties properties, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(properties);

        if (string.IsNullOrWhiteSpace(properties.Secret))
        {
            throw new ArgumentException("JWT secret must not be empty.", nameof(properties));
        }

        var keyBytes = Convert.FromBase64String(properties.Secret);
        if (keyBytes.Length < 32)
        {
            throw new ArgumentException(
                "JWT Base64-decoded secret must be at least 256 bits (32 bytes).",
                nameof(properties));
        }

        _signingKey = new SymmetricSecurityKey(keyBytes);
        _signingAlgorithm = ResolveSigningAlgorithm(keyBytes.Length);
        ExpirationSeconds = properties.ExpirationSeconds;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _tokenHandler = new JwtSecurityTokenHandler { MapInboundClaims = false };
    }

    public string Generate(UserModel user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var issuedAt = _timeProvider.GetUtcNow();
        var expiration = issuedAt.AddSeconds(ExpirationSeconds);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.Value),
            new Claim(RoleClaim, user.Role.ToString().ToUpperInvariant()),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                issuedAt.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var credentials = new SigningCredentials(_signingKey, _signingAlgorithm);

        var token = new JwtSecurityToken(
            claims: claims,
            notBefore: issuedAt.UtcDateTime,
            expires: expiration.UtcDateTime,
            signingCredentials: credentials);

        return _tokenHandler.WriteToken(token);
    }

    public JwtPrincipal Parse(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new SecurityTokenException("Token must not be empty.");
        }

        var principal = _tokenHandler.ValidateToken(
            token,
            CreateTokenValidationParameters(),
            out _);

        var userId = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        var roleValue = principal.FindFirst(RoleClaim)?.Value;

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleValue))
        {
            throw new SecurityTokenException("Token is missing required claims ('sub' or 'role').");
        }

        if (!Enum.TryParse<UserRole>(roleValue, ignoreCase: true, out var role))
        {
            throw new ArgumentException($"Invalid role claim value: '{roleValue}'.");
        }

        return new JwtPrincipal(userId, role);
    }

    public TokenValidationParameters CreateTokenValidationParameters() =>
        new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = RoleClaim,
            LifetimeValidator = (notBefore, expires, _, _) =>
            {
                var now = _timeProvider.GetUtcNow().UtcDateTime;
                if (notBefore.HasValue && now < notBefore.Value)
                {
                    return false;
                }

                return expires.HasValue && now < expires.Value;
            }
        };

    private static string ResolveSigningAlgorithm(int keyLengthBytes) => keyLengthBytes switch
    {
        >= 64 => SecurityAlgorithms.HmacSha512,
        >= 48 => SecurityAlgorithms.HmacSha384,
        _ => SecurityAlgorithms.HmacSha256
    };
}

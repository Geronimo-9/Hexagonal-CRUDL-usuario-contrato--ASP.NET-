# Capa `Security` migrada a C# / ASP.NET Core (.NET 8+)

## Paquetes NuGet requeridos

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

## Registro en `Program.cs`

```csharp
using Jcaa.UsersManagement.Infrastructure.Adapter.DependencyInjection;
using Jcaa.UsersManagement.Infrastructure.Config;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.DependencyInjection;
using Jcaa.UsersManagement.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddInfrastructureAdapters(builder.Configuration);
builder.Services.AddInfrastructureConfiguration(builder.Configuration);
builder.Services.AddSecurityConfiguration(builder.Configuration);
builder.Services.AddRestEntrypoint();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Swagger se registra antes de Authentication/Authorization para mantener acceso público.
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## Configuración en `appsettings.json`

`Secret` debe estar codificado en **Base64** con al menos **32 bytes (256 bits)** al decodificarse (misma regla que `Keys.hmacShaKeyFor` en JJWT):

```json
{
  "Jwt": {
    "Secret": "c2VjcmV0LWtleS1mb3Itand0LXNpZ25pbmctMzItYnl0ZXMtbWlu",
    "ExpirationSeconds": 3600
  }
}
```

## Equivalencias respecto a Spring Security

- **`JwtProperties` -> `JwtProperties`**: Vinculado a la sección `"Jwt"` con validación al iniciar (`ValidateOnStart()`).
- **`JwtPrincipal` -> `JwtPrincipal`**: `record` inmutable con `(UserId, Role)`.
- **`JwtTokenService` -> `IJwtTokenService` + `JwtTokenService`**:
  - Firma HMAC-SHA automática según tamaño de clave (HS256 / HS384 / HS512), igual que `Keys.hmacShaKeyFor`.
  - Usa `TimeProvider` (equivalente a `java.time.Clock`) para facilitar pruebas unitarias.
  - Emite claims `sub`, `role` (en mayúsculas) e `iat`, sin remapeo de claims (`MapInboundClaims = false`).
- **`JwtAuthenticationFilter` -> `JwtBearer` + `JwtAuthenticationEvents`**:
  - ASP.NET Core valida el header `Authorization: Bearer <token>` mediante `JwtBearerHandler`.
  - `JwtAuthenticationEvents` verifica que `sub` y `role` sean válidos y delega respuestas 401/403.
- **`RestAuthenticationEntryPoint` / `RestAccessDeniedHandler`**:
  - Devuelven `ApiErrorResponse` en JSON con códigos `401` y `403` y los mismos mensajes del proyecto original.
- **`SecurityConfig` -> `SecurityConfig` + `AuthorizationPolicies` + `SecurityAuthorizationConvention`**:
  - Configura autenticación stateless por JWT, `FallbackPolicy` autenticada y aplica automáticamente la matriz de roles sobre `/api/users` y `/api/contratos`:
    - `POST /api/auth/login`, `POST /api/users`, Swagger UI: públicos.
    - `GET /api/users/**`, `GET /api/contratos/**`: `ADMIN` o `REVIEWER`.
    - `PUT/DELETE /api/users/**`, `POST/PUT/DELETE /api/contratos/**`: solo `ADMIN`.

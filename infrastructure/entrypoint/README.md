# Capa `Entrypoint` migrada a C# / ASP.NET Core (.NET 8+)

## Registro en `Program.cs`

```csharp
using Jcaa.UsersManagement.Infrastructure.Entrypoint.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRestEntrypoint();
// Opcional si también ejecutas la interfaz de consola:
// builder.Services.AddDesktopEntrypoint();

var app = builder.Build();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## Notas clave de la migración

1. **Documentación OpenAPI / Swagger integrada en los controladores**:
   - En Spring Boot, `springdoc` lee anotaciones desde interfaces (`UserRestControllerDocs`, `ContratoRestControllerDocs`).
   - En ASP.NET Core, los generadores OpenAPI (nativo de .NET 9+ o `Swashbuckle.AspNetCore`) inspeccionan directamente las clases de los controladores. Por ello, los metadatos OpenAPI (`[Tags]`, `[EndpointSummary]`, `[EndpointDescription]`, `[ProducesResponseType]`, `[Produces("application/json")]` y comentarios XML) se integraron directamente en `AuthRestController`, `UserRestController` y `ContratoRestController`.

2. **Autenticación JWT (`[Authorize]` / `[AllowAnonymous]`)**:
   - `ContratoRestController` requiere autenticación en todos sus endpoints (`[Authorize]`).
   - `UserRestController` requiere autenticación en `GET`, `PUT` y `DELETE`, dejando `POST /api/users` público con `[AllowAnonymous]`, igual que el diseño original en `UserRestControllerDocs`.
   - `AuthRestController` expone `POST /api/auth/login` con `[AllowAnonymous]`.

3. **Manejo global de errores (`GlobalExceptionHandler`)**:
   - Implementa `IExceptionHandler` de ASP.NET Core 8+ en lugar de `@RestControllerAdvice`.
   - Los errores de validación de entrada (`ModelState`, equivalente a `MethodArgumentNotValidException`) se formatean en `EntrypointServiceCollectionExtensions` con el mismo formato `ApiErrorResponse(400, "campo: mensaje, ...")`.

4. **Corrección menor de nombre**:
   - `UpdatContratoRestRequest.java` se normalizó a `UpdateContratoRestRequest.cs`.

5. **Contratos esperados del resto de capas**:
   - `Jcaa.UsersManagement.Application.Port.In`: `ICreateUserUseCase`, `IUpdateUserUseCase`, `IDeleteUserUseCase`, `IGetUserByIdUseCase`, `IGetAllUsersUseCase`, `ILoginUseCase`, `ICreateContratoUseCase`, `IUpdateContratoUseCase`, `IDeleteContratoUseCase`, `IGetContratoByIdUseCase`, `IGetAllContratoUseCase` (con `ExecuteAsync`).
   - `Jcaa.UsersManagement.Application.Service.Dto.Command` y `Query`.
   - `Jcaa.UsersManagement.Domain.Exception`: `DomainException`, `UserNotFoundException`, `UserAlreadyExistsException`, `InvalidCredentialsException`, `ContratoNotFoundException`.
   - `Jcaa.UsersManagement.Infrastructure.Security`: `IJwtTokenService` (`string Generate(UserModel user)`, `long ExpirationSeconds { get; }`).

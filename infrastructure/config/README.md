# Capa `Config` migrada a C# / ASP.NET Core (.NET 8+)

## Paquetes NuGet requeridos

```bash
dotnet add package MySqlConnector
dotnet add package Swashbuckle.AspNetCore
dotnet add package Microsoft.Extensions.Hosting.Abstractions
dotnet add package Microsoft.Extensions.Options.ConfigurationExtensions
```

## Registro en `Program.cs`

```csharp
using Jcaa.UsersManagement.Infrastructure.Adapter.DependencyInjection;
using Jcaa.UsersManagement.Infrastructure.Config;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddInfrastructureAdapters(builder.Configuration);
builder.Services.AddInfrastructureConfiguration(builder.Configuration);
builder.Services.AddRestEntrypoint();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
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

```json
{
  "Database": {
    "Host": "localhost",
    "Port": 3306,
    "DatabaseName": "users_management",
    "Username": "root",
    "Password": "your-password",
    "SslMode": "Preferred"
  },
  "Smtp": {
    "Host": "smtp.example.com",
    "Port": 587,
    "Username": "user@example.com",
    "Password": "your-password",
    "FromAddress": "no-reply@example.com",
    "FromName": "Users Management"
  },
  "AsyncNotification": {
    "CorePoolSize": 2,
    "MaxPoolSize": 4,
    "QueueCapacity": 100,
    "ShutdownWaitSeconds": 30,
    "WorkerNamePrefix": "email-notification-"
  }
}
```

## Equivalencias respecto a Spring Boot

- **`AsyncNotificationConfig` (`@EnableAsync` + `ThreadPoolTaskExecutor`) -> `AsyncNotificationConfig` + `INotificationTaskQueue` + `NotificationBackgroundService`**:
  Usa `System.Threading.Channels` con capacidad acotada (`100`), workers concurrentes (`4`) y espera ordenada en apagado (`30s`), creando un `IServiceScope` independiente por notificación.
- **`DataSourceSpringConfig` (`HikariDataSource`) -> `DataSourceConfig`**:
  Aplica el mismo pool sobre `MySqlDataSource` (`MinimumPoolSize = 2`, `MaximumPoolSize = 10`, `ConnectionTimeout = 30s`) y reemplaza cualquier registro básico previo de `MySqlDataSource`.
- **`SmtpSpringConfig` -> `SmtpConfiguration`**:
  Vincula y valida `SmtpConfig` al iniciar la aplicación (`ValidateOnStart()`).
- **`OpenApiConfig` -> `OpenApiConfig`**:
  Configura el esquema `bearerAuth` (HTTP Bearer JWT) en Swagger/OpenAPI y carga automáticamente los comentarios XML si están habilitados en el `.csproj`.
- **`ConfigurationException` -> `ConfigurationException`**:
  Mantiene el factory method `BecauseLoadFailed(Exception cause)` y agrega `BecauseInvalidConfiguration(string details)`.

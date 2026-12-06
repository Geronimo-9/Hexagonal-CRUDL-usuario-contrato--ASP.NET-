# Capa `Adapter` migrada a C# / ASP.NET Core (.NET 8+)

## Paquetes NuGet requeridos

```bash
dotnet add package MailKit
dotnet add package MySqlConnector
dotnet add package Microsoft.Extensions.Options.ConfigurationExtensions
dotnet add package Microsoft.Extensions.Logging.Abstractions
```

## Registro en `Program.cs`

```csharp
using Jcaa.UsersManagement.Infrastructure.Adapter.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureAdapters(builder.Configuration);
```

## Configuración sugerida en `appsettings.json`

```json
{
  "Smtp": {
    "Host": "smtp.example.com",
    "Port": 587,
    "Username": "user@example.com",
    "Password": "your-password",
    "FromAddress": "no-reply@example.com",
    "FromName": "Users Management"
  },
  "Database": {
    "Host": "localhost",
    "Port": 3306,
    "DatabaseName": "users_management",
    "Username": "root",
    "Password": "your-password",
    "SslMode": "Preferred"
  }
}
```

## Equivalencias aplicadas respecto a Java / Spring Boot

- **`JavaMail` -> `MailKit` (`SmtpEmailSenderAdapter`)**: `MailKit` es la librería recomendada oficialmente por Microsoft para envío SMTP en ASP.NET Core.
- **`javax.sql.DataSource` / JDBC -> `MySqlDataSource` (`MySqlConnector`)**: Manejo asíncrono nativo con `async`/`await` y parámetros nombrados (`@param`).
- **`@Component` / `@Repository` -> `AdapterServiceCollectionExtensions`**: Registro de dependencias mediante `IServiceCollection` e `IOptions<T>`.
- **`Optional<T>` -> Nullable Reference Types (`T?`)** y **`LocalDate` -> `DateOnly`**.
- **Namespaces esperados del resto de capas**:
  - `Jcaa.UsersManagement.Application.Port.Out` (`IEmailSenderPort`, `ISaveUserPort`, `IUpdateUserPort`, `IGetUserByIdPort`, `IGetUserByEmailPort`, `IGetAllUsersPort`, `IDeleteUserPort`, `ISaveContratoPort`, `IUpdateContratoPort`, `IGetContratoByIdPort`, `IGetAllContratoPort`, `IDeleteContratoPort`)
  - `Jcaa.UsersManagement.Domain.Model` (`UserModel`, `Contrato`, `EmailDestinationModel`)
  - `Jcaa.UsersManagement.Domain.ValueObject` y `Jcaa.UsersManagement.Domain.ValueObject.Contrato`
  - `Jcaa.UsersManagement.Domain.Enums` (`UserRole`, `UserStatus`, `Estado`, `FrecuenciaPago`)
  - `Jcaa.UsersManagement.Domain.Exception` (`EmailSenderException`, `UserNotFoundException`, `ContratoNotFoundException`)

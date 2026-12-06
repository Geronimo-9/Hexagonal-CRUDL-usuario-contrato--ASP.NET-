using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Services;

public class EmailNotificationService
{
    private const string SubjectCreated = "Tu cuenta ha sido creada — Gestion de Usuarios";
    private const string SubjectUpdated = "Tu cuenta ha sido actualizada — Gestion de Usuarios";
    private const string SubjectContratoCreated = "Nuevo contrato registrado — Gestion de Contratos";
    private const string SubjectContratoUpdated = "Contrato actualizado — Gestion de Contratos";

    private const string TokenName = "name";
    private const string TokenEmail = "email";
    private const string TokenPassword = "password";
    private const string TokenRole = "role";
    private const string TokenStatus = "status";

    private const string TokenEmpresa = "empresa";
    private const string TokenEmpleado = "empleado";
    private const string TokenMonto = "monto";
    private const string TokenFrecuencia = "frecuenciaPago";
    private const string TokenFechaInicio = "fechaInicio";
    private const string TokenFechaFin = "fechaFin";
    private const string TokenEstado = "estado";

    private readonly IEmailSenderPort _emailSenderPort;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        IEmailSenderPort emailSenderPort,
        ILogger<EmailNotificationService>? logger = null)
    {
        _emailSenderPort = emailSenderPort ?? throw new ArgumentNullException(nameof(emailSenderPort));
        _logger = logger ?? NullLogger<EmailNotificationService>.Instance;
    }

    public virtual void NotifyUserCreated(UserModel user, string plainPassword)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(plainPassword);

        var template = LoadTemplate("user-created.html");
        var body = RenderTemplate(
            template,
            new Dictionary<string, string>
            {
                [TokenName] = user.Name.Value,
                [TokenEmail] = user.Email.Value,
                [TokenPassword] = plainPassword,
                [TokenRole] = user.Role.ToString()
            });

        SendOrLog(BuildDestination(user, SubjectCreated, body));
    }


    private static async Task<string> LoadTemplateAsync(string templateFileName)
{
    var templatePath = Path.Combine(
        AppContext.BaseDirectory,
        "Resource",
        "Templates",
        templateFileName);

    if (!File.Exists(templatePath))
    {
        throw new FileNotFoundException(
            $"No se encontró la plantilla de correo en: {templatePath}",
            templatePath);
    }

    return await File.ReadAllTextAsync(templatePath);
}

    public virtual Task NotifyUserCreatedAsync(UserModel user, string plainPassword) =>
        Task.Run(() => NotifyUserCreated(user, plainPassword));

    public virtual void NotifyUserUpdated(UserModel user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var template = LoadTemplate("user-updated.html");
        var body = RenderTemplate(
            template,
            new Dictionary<string, string>
            {
                [TokenName] = user.Name.Value,
                [TokenEmail] = user.Email.Value,
                [TokenRole] = user.Role.ToString(),
                [TokenStatus] = user.Status.ToString()
            });

        SendOrLog(BuildDestination(user, SubjectUpdated, body));
    }

    public virtual Task NotifyUserUpdatedAsync(UserModel user) =>
        Task.Run(() => NotifyUserUpdated(user));

    public virtual void NotifyContratoCreated(Contrato contrato, UserModel user)
    {
        ArgumentNullException.ThrowIfNull(contrato);
        ArgumentNullException.ThrowIfNull(user);

        var template = LoadTemplate("contrato-created.html");
        var body = RenderTemplate(
            template,
            new Dictionary<string, string>
            {
                [TokenEmpleado] = contrato.Empleado.Value,
                [TokenEmpresa] = contrato.Empresa.Value,
                [TokenMonto] = contrato.Monto.ToString(),
                [TokenFrecuencia] = contrato.FrecuenciaPago.ToString(),
                [TokenFechaInicio] = contrato.FechaInicio.ToString(),
                [TokenFechaFin] = contrato.FechaFin.ToString(),
                [TokenEstado] = contrato.Estado.ToString()
            });

        SendOrLog(BuildDestination(user, SubjectContratoCreated, body));
    }

    public virtual Task NotifyContratoCreatedAsync(Contrato contrato, UserModel user) =>
        Task.Run(() => NotifyContratoCreated(contrato, user));

    public virtual void NotifyContratoUpdated(Contrato contrato, UserModel user)
    {
        ArgumentNullException.ThrowIfNull(contrato);
        ArgumentNullException.ThrowIfNull(user);

        var template = LoadTemplate("contrato-updated.html");
        var body = RenderTemplate(
            template,
            new Dictionary<string, string>
            {
                [TokenEmpleado] = contrato.Empleado.Value,
                [TokenEmpresa] = contrato.Empresa.Value,
                [TokenMonto] = contrato.Monto.ToString(),
                [TokenFrecuencia] = contrato.FrecuenciaPago.ToString(),
                [TokenFechaInicio] = contrato.FechaInicio.ToString(),
                [TokenFechaFin] = contrato.FechaFin.ToString(),
                [TokenEstado] = contrato.Estado.ToString()
            });

        SendOrLog(BuildDestination(user, SubjectContratoUpdated, body));
    }

    public virtual Task NotifyContratoUpdatedAsync(Contrato contrato, UserModel user) =>
        Task.Run(() => NotifyContratoUpdated(contrato, user));

    private static EmailDestinationModel BuildDestination(
        UserModel user,
        string subject,
        string body)
    {
        return new EmailDestinationModel(
            user.Email.Value,
            user.Name.Value,
            subject,
            body);
    }

    private string LoadTemplate(string templateName)
    {
        var path = $"/templates/{templateName}";
        try
        {
            using var inputStream = OpenResourceStream(path);
            if (inputStream is null)
            {
                throw EmailSenderException.BecauseSendFailed(
                    new InvalidOperationException($"Template not found: {path}"));
            }

            using var reader = new StreamReader(inputStream, Encoding.UTF8);
            return reader.ReadToEnd();
        }
        catch (IOException ioException)
        {
            throw EmailSenderException.BecauseSendFailed(ioException);
        }
    }

    protected internal virtual Stream? OpenResourceStream(string path)
    {
        var normalized = path.TrimStart('/');
        var fileName = Path.GetFileName(normalized);
        var assembly = GetType().Assembly;

        var resourceSuffix = normalized.Replace('/', '.');
        var resourceName = assembly
            .GetManifestResourceNames()
            .FirstOrDefault(name =>
                name.EndsWith(resourceSuffix, StringComparison.OrdinalIgnoreCase) ||
                name.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName is not null)
        {
            return assembly.GetManifestResourceStream(resourceName);
        }

        var candidatePaths = new[]
        {
            Path.Combine(AppContext.BaseDirectory, normalized),
            Path.Combine(AppContext.BaseDirectory, "Templates", fileName),
            Path.Combine(AppContext.BaseDirectory, "templates", fileName)
        };

        foreach (var candidate in candidatePaths)
        {
            if (File.Exists(candidate))
            {
                return File.OpenRead(candidate);
            }
        }

        return null;
    }

    private static string RenderTemplate(
        string template,
        IReadOnlyDictionary<string, string> values)
    {
        var result = template;
        foreach (var tokenEntry in values)
        {
            var token = "{{" + tokenEntry.Key + "}}";
            result = result.Replace(token, tokenEntry.Value, StringComparison.Ordinal);
        }

        return result;
    }

    private void SendOrLog(EmailDestinationModel destination)
    {
        try
        {
            _emailSenderPort.Send(destination);
        }
        catch (EmailSenderException senderException)
        {
            _logger.LogWarning(
                senderException,
                "[EmailNotificationService] correo no enviado. Causa: {Message}",
                senderException.Message);
            throw;
        }
    }
}

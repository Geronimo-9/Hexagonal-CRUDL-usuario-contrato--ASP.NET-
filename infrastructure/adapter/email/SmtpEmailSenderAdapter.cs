using System.Text;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Email;

public sealed class SmtpEmailSenderAdapter : IEmailSenderPort
{
    private const string LogSent = "[SmtpEmailSenderAdapter] correo enviado exitosamente.";

    private readonly SmtpConfig _config;
    private readonly ILogger<SmtpEmailSenderAdapter> _logger;

    public SmtpEmailSenderAdapter(
        IOptions<SmtpConfig> configOptions,
        ILogger<SmtpEmailSenderAdapter> logger)
    {
        _config = configOptions.Value;
        _logger = logger;
    }

    public async Task SendAsync(
        EmailDestinationModel destination,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var message = BuildMessage(destination);

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _config.Host,
                _config.Port,
                SecureSocketOptions.StartTls,
                cancellationToken);

            await client.AuthenticateAsync(
                _config.Username,
                _config.Password,
                cancellationToken);

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);

            _logger.LogInformation(LogSent);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw EmailSenderException.BecauseSmtpFailed(
                destination.DestinationEmail,
                exception.Message);
        }
    }

public void Send(EmailDestinationModel destination)
        => SendAsync(destination).GetAwaiter().GetResult();

    private MimeMessage BuildMessage(EmailDestinationModel destination)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(Encoding.UTF8, _config.FromName, _config.FromAddress));
        message.To.Add(new MailboxAddress(
            Encoding.UTF8,
            destination.DestinationName,
            destination.DestinationEmail));
        message.Subject = destination.Subject;

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = destination.Body
        };
        message.Body = bodyBuilder.ToMessageBody();

        return message;
    }
}

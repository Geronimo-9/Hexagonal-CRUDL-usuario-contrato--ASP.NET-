using System;

namespace UsersManagement.Domain.Exceptions;

public sealed class EmailSenderException : DomainException
{
    private const string DefaultMessage = "La notificación por correo no pudo ser enviada.";
    private const string MessageWithDetail = "No se pudo enviar el correo a '{0}'. Error SMTP: {1}";

    public EmailSenderException(string message)
        : base(message)
    {
    }

    public EmailSenderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public static EmailSenderException BecauseSmtpFailed(string destinationEmail, string smtpError)
    {
        return new EmailSenderException(string.Format(MessageWithDetail, destinationEmail, smtpError));
    }

    public static EmailSenderException BecauseSendFailed(Exception cause)
    {
        return new EmailSenderException($"{DefaultMessage} Detalle: {cause.InnerException?.Message ?? cause.Message}", cause);
    }
}


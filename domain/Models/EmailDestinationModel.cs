using System;

namespace UsersManagement.Domain.Models;

public sealed record EmailDestinationModel
{
    public string DestinationEmail { get; }
    public string DestinationName { get; }
    public string Subject { get; }
    public string Body { get; }

    public EmailDestinationModel(
        string destinationEmail,
        string destinationName,
        string subject,
        string body)
    {
        DestinationEmail = ValidateNotBlank(
            destinationEmail,
            nameof(destinationEmail),
            "El email del destinatario es requerido.");
        DestinationName = ValidateNotBlank(
            destinationName,
            nameof(destinationName),
            "El nombre del destinatario es requerido.");
        Subject = ValidateNotBlank(
            subject,
            nameof(subject),
            "El asunto es requerido.");
        Body = ValidateNotBlank(
            body,
            nameof(body),
            "El cuerpo del mensaje es requerido.");
    }

    private static string ValidateNotBlank(string value, string paramName, string errorMessage)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName, errorMessage);
        }

        if (value.Trim().Length == 0)
        {
            throw new ArgumentException(errorMessage, paramName);
        }

        return value;
    }
}

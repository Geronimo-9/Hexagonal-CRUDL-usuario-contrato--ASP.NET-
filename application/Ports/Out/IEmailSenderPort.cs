using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IEmailSenderPort
{
    void Send(EmailDestinationModel destination);
}

using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Ports.Out;

public interface IDeleteUserPort
{
    void Delete(UserId userId);
}

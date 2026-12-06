using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface ISaveUserPort
{
    UserModel Save(UserModel user);
}

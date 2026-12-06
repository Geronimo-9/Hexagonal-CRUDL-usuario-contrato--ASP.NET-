using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IUpdateUserPort
{
    UserModel Update(UserModel user);
}

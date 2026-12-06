using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Ports.Out;

public interface IGetUserByEmailPort
{
    UserModel? GetByEmail(UserEmail email);
}

using System.Collections.Generic;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.Out;

public interface IGetAllUsersPort
{
    IReadOnlyList<UserModel> GetAll();
}

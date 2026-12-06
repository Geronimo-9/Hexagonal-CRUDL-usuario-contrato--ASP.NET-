using UsersManagement.Application.Ports.In;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Dto;
using Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Mapper;

namespace Jcaa.UsersManagement.Infrastructure.Entrypoint.Desktop.Controller;

public sealed class UserController
{
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly IUpdateUserUseCase _updateUserUseCase;
    private readonly IDeleteUserUseCase _deleteUserUseCase;
    private readonly IGetUserByIdUseCase _getUserByIdUseCase;
    private readonly IGetAllUsersUseCase _getAllUsersUseCase;
    private readonly ILoginUseCase _loginUseCase;

    public UserController(
        ICreateUserUseCase createUserUseCase,
        IUpdateUserUseCase updateUserUseCase,
        IDeleteUserUseCase deleteUserUseCase,
        IGetUserByIdUseCase getUserByIdUseCase,
        IGetAllUsersUseCase getAllUsersUseCase,
        ILoginUseCase loginUseCase)
    {
        _createUserUseCase = createUserUseCase;
        _updateUserUseCase = updateUserUseCase;
        _deleteUserUseCase = deleteUserUseCase;
        _getUserByIdUseCase = getUserByIdUseCase;
        _getAllUsersUseCase = getAllUsersUseCase;
        _loginUseCase = loginUseCase;
    }

    public async Task<IReadOnlyList<UserResponse>> ListAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await _getAllUsersUseCase.ExecuteAsync(cancellationToken);
        return UserDesktopMapper.ToResponseList(users);
    }

    public async Task<UserResponse> FindUserByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var query = UserDesktopMapper.ToGetByIdQuery(id);
        var user = await _getUserByIdUseCase.ExecuteAsync(query, cancellationToken);
        return UserDesktopMapper.ToResponse(user);
    }

    public async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = UserDesktopMapper.ToCreateCommand(request);
        var user = await _createUserUseCase.ExecuteAsync(command, cancellationToken);
        return UserDesktopMapper.ToResponse(user);
    }

    public async Task<UserResponse> UpdateUserAsync(
        UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = UserDesktopMapper.ToUpdateCommand(request);
        var user = await _updateUserUseCase.ExecuteAsync(command, cancellationToken);
        return UserDesktopMapper.ToResponse(user);
    }

    public async Task DeleteUserAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var command = UserDesktopMapper.ToDeleteCommand(id);
        await _deleteUserUseCase.ExecuteAsync(command, cancellationToken);
    }

    public async Task<UserResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = UserDesktopMapper.ToLoginCommand(request);
        var user = await _loginUseCase.ExecuteAsync(command, cancellationToken);
        return UserDesktopMapper.ToResponse(user);
    }
}

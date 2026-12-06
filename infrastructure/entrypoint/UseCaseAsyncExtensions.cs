using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Services.Dto.Queries;
using UsersManagement.Domain.Models;

namespace UsersManagement.Application.Ports.In;

public static class UseCaseAsyncExtensions
{
    public static Task<UserModel> ExecuteAsync(this ICreateUserUseCase useCase, CreateUserCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(command));

    public static Task<UserModel> ExecuteAsync(this IUpdateUserUseCase useCase, UpdateUserCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(command));

    public static Task ExecuteAsync(this IDeleteUserUseCase useCase, DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        useCase.Execute(command);
        return Task.CompletedTask;
    }

    public static Task<UserModel> ExecuteAsync(this IGetUserByIdUseCase useCase, GetUserByIdQuery query, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(query));

    public static Task<IReadOnlyList<UserModel>> ExecuteAsync(this IGetAllUsersUseCase useCase, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute());

    public static Task<UserModel> ExecuteAsync(this ILoginUseCase useCase, LoginCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(command));

    public static Task<Contrato> ExecuteAsync(this ICreateContratoUseCase useCase, CreateContratoCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(command));

    public static Task<Contrato> ExecuteAsync(this IUpdateContratoUseCase useCase, UpdateContratoCommand command, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(command));

    public static Task ExecuteAsync(this IDeleteContratoUseCase useCase, DeleteContratoCommand command, CancellationToken cancellationToken = default)
    {
        useCase.Execute(command);
        return Task.CompletedTask;
    }

    public static Task<Contrato> ExecuteAsync(this IGetContratoByIdUseCase useCase, GetContratoByIdQuery query, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute(query));

    public static Task<IReadOnlyList<Contrato>> ExecuteAsync(this IGetAllContratoUseCase useCase, CancellationToken cancellationToken = default)
        => Task.FromResult(useCase.Execute());
}
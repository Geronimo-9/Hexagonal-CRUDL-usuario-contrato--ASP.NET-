using System;
using UsersManagement.Application.Ports.In;
using UsersManagement.Application.Ports.Out;
using UsersManagement.Application.Services.Dto.Commands;
using UsersManagement.Application.Validation;
using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Exceptions;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Application.Services;

public sealed class LoginService : ILoginUseCase
{
    private readonly IGetUserByEmailPort _getUserByEmailPort;
    private readonly IObjectValidator _validator;

    public LoginService(
        IGetUserByEmailPort getUserByEmailPort,
        IObjectValidator validator)
    {
        _getUserByEmailPort = getUserByEmailPort ?? throw new ArgumentNullException(nameof(getUserByEmailPort));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public UserModel Execute(LoginCommand command)
    {
        ValidateCommand(command);

        var email = new UserEmail(command.Email);
        var user = FindUserOrFailWithInvalidCredentials(email);

        VerifyPasswordOrFail(command.Password, user);
        EnsureUserIsActiveOrFail(user);

        return user;
    }

    private void ValidateCommand(LoginCommand command)
    {
        _validator.ValidateAndThrow(command);
    }

    private UserModel FindUserOrFailWithInvalidCredentials(UserEmail email)
    {
        return _getUserByEmailPort.GetByEmail(email)
            ?? throw InvalidCredentialsException.BecauseCredentialsAreInvalid();
    }

    private static void VerifyPasswordOrFail(string plainPassword, UserModel user)
    {
        if (!user.Password.VerifyPlain(plainPassword))
        {
            throw InvalidCredentialsException.BecauseCredentialsAreInvalid();
        }
    }

    private static void EnsureUserIsActiveOrFail(UserModel user)
    {
        if (user.Status != UserStatus.ACTIVE)
        {
            throw InvalidCredentialsException.BecauseUserIsNotActive();
        }
    }
}

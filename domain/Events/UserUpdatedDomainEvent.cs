using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UsersManagement.Domain.Models;

namespace UsersManagement.Domain.Events;

public sealed class UserUpdatedDomainEvent : DomainEvent
{
    private const string DefaultEventName = "user.updated";

    public UserModel User { get; }

    public UserUpdatedDomainEvent(UserModel user)
        : base(DefaultEventName)
    {
        User = user ?? throw new ArgumentNullException(nameof(user));
    }

    public override IReadOnlyDictionary<string, string> Payload()
    {
        return new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            ["id"] = User.Id.Value,
            ["name"] = User.Name.Value,
            ["email"] = User.Email.Value,
            ["role"] = User.Role.ToString(),
            ["status"] = User.Status.ToString()
        });
    }
}

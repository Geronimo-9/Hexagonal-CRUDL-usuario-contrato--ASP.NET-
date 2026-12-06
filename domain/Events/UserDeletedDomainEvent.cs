using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UsersManagement.Domain.ValueObjects;

namespace UsersManagement.Domain.Events;

public sealed class UserDeletedDomainEvent : DomainEvent
{
    private const string DefaultEventName = "user.deleted";

    public UserId UserId { get; }

    public UserDeletedDomainEvent(UserId userId)
        : base(DefaultEventName)
    {
        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
    }

    public override IReadOnlyDictionary<string, string> Payload()
    {
        return new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            ["id"] = UserId.Value
        });
    }
}

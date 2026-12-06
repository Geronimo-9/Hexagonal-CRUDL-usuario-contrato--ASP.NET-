using System;
using System.Collections.Generic;

namespace UsersManagement.Domain.Events;

public abstract class DomainEvent
{
    public string EventName { get; }
    public DateTime OccurredOn { get; }

    protected DomainEvent(string eventName)
    {
        EventName = eventName;
        OccurredOn = DateTime.Now;
    }

    public abstract IReadOnlyDictionary<string, string> Payload();
}

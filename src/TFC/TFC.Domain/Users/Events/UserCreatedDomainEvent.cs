using TFC.Domain.Abstractions;

namespace TFC.Domain.Users.Events;

public sealed record UserCreatedDomainEvent(UserId UserId) : IDomainEvent;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.EmbeddedEntities;

namespace EventManagement.Events.Domain.DomainEvents
{
	public sealed record EventCreatedDomainEvent(EventId EventId, Guid Id) : DomainEvent(Id);
	public sealed record EventDeletedDomainEvent(EventId EventId, Guid Id) : DomainEvent(Id);
}

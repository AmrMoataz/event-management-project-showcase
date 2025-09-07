using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.EmbeddedEntities;

namespace EventManagement.Events.Domain.DomainEvents
{
	public sealed record OrganizationCreatedDomainEvent(OrganizationId OrganizationId, Guid Id) : DomainEvent(Id);
	public sealed record OrganizationUpdatedDomainEvent(OrganizationId OrganizationId, string OldName, Guid Id) : DomainEvent(Id);
	public sealed record OrganizationDeletedDomainEvent(OrganizationId OrganizationId, Guid Id) : DomainEvent(Id);
	public sealed record OrganizationEventAddedDomainEvent(OrganizationId OrganizationId, EventId EventId, Guid Id) : DomainEvent(Id);
}

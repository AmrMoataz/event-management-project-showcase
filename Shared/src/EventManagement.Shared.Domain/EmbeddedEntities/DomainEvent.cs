using Elnajjar.CQRS.Contracts;

namespace EventManagement.Shared.Domain.EmbeddedEntities
{
	public record DomainEvent(Guid Id) : INotification;
}

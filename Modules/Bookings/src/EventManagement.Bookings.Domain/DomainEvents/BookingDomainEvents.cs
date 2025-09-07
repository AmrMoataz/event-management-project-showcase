using EventManagement.Bookings.Domain.ValueObjects;
using EventManagement.Shared.Domain.EmbeddedEntities;

namespace EventManagement.Bookings.Domain.DomainEvents
{
	public sealed record BookingCreatedDomainEvent(BookingId BookingId, Guid Id) : DomainEvent(Id);
	public sealed record BookingCanceledDomainEvent(BookingId BookingId, Guid Id) : DomainEvent(Id);
	public sealed record BookingTicketsChangedDomainEvent(BookingId BookingId, List<Ticket> Tickets, Guid Id) : DomainEvent(Id);
}

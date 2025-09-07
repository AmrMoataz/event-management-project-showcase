using EventManagement.Bookings.Domain.DomainEvents;
using EventManagement.Bookings.Domain.Enums;
using EventManagement.Bookings.Domain.ValueObjects;
using EventManagement.Shared.Domain;

namespace EventManagement.Bookings.Domain.Entities
{
	public sealed class Booking : EntityBase
	{
		private Booking() { }

		private readonly HashSet<Ticket> _tickets = new();

		public BookingId Id { get; init; }
		public string EventTitle { get; private set; }  // Denormalized for querying
		public string CustomerId { get; private set; }
		public CustomerInfo Customer { get; private set; }
		public Money TotalPrice { get; private set; }
		public BookingStatus Status { get; private set; }
		public DateTimeOffset BookingDate { get; private set; }
		public string? CancellationReason { get; private set; }
		public Guid EventId { get; private set; }

		public IReadOnlyCollection<Ticket> Tickets  => _tickets.ToList().AsReadOnly();

		public static Booking Create(Guid eventId, string eventTitle, CustomerInfo customer, DateTimeOffset utcNow)
		{
			var newBooking = new Booking
			{
				Id = new BookingId(Guid.NewGuid()),
				EventId = eventId,
				EventTitle = eventTitle,
				CustomerId = customer.Id,
				Customer = customer,
				TotalPrice = new Money(0, "USD"),
				Status = BookingStatus.PendingPayment,
				BookingDate = utcNow
			};

			newBooking.RaiseDomainEvent(new BookingCreatedDomainEvent(newBooking.Id, Guid.NewGuid()));
			return newBooking;
		}

		public void AddTicket(int quantity, string ticketType, string description, Money price)
		{
			var newTicket = new Ticket("tkt_001", ticketType, description, price, quantity);
			TotalPrice = TotalPrice with { Amount = TotalPrice.Amount + (newTicket.Price.Amount * newTicket.Quantity), Currency = newTicket.Price.Currency };
			_tickets.Add(newTicket);
		
			RaiseDomainEvent(new BookingTicketsChangedDomainEvent(Id, Tickets.ToList().ToList(), Guid.NewGuid()));
		}

		public void Cancel(string reason)
		{
			Status = BookingStatus.Cancelled;
			CancellationReason = reason;

			RaiseDomainEvent(new BookingCanceledDomainEvent(Id, Guid.NewGuid()));
		}

		public static Booking FromPersistence(
		BookingId id,
		Guid eventId,
		string eventTitle,
		string customerId,
		CustomerInfo customer,
		Money totalPrice,
		BookingStatus status,
		DateTimeOffset bookingDate,
		string cancellationReason,
		IEnumerable<Ticket> tickets)
		{
			var booking = new Booking
			{
				Id = id,
				EventId = eventId,
				EventTitle = eventTitle,
				CustomerId = customerId,
				Customer = customer,
				TotalPrice = totalPrice,
				Status = status,
				BookingDate = bookingDate,
				CancellationReason = cancellationReason
			};

			// Use reflection to add tickets to the private collection
			var ticketsField = typeof(Booking).GetField("_tickets",
				System.Reflection.BindingFlags.NonPublic |
				System.Reflection.BindingFlags.Instance);
			var ticketsList = (HashSet<Ticket>)ticketsField.GetValue(booking);
			foreach (var ticket in tickets)
			{
				ticketsList.Add(ticket);
			}

			return booking;
		}
	}
}

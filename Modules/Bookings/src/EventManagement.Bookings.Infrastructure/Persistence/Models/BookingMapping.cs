using EventManagement.Bookings.Domain.Entities;
using EventManagement.Bookings.Domain.Enums;
using EventManagement.Bookings.Domain.ValueObjects;

namespace EventManagement.Bookings.Infrastructure.Persistence.Models
{
	public static class BookingMapping
	{
		public static BookingDocument ToDocument(this Booking booking)
		{
			return new BookingDocument
			{
				Id = booking.Id.Value,
				EventId = booking.EventId,
				EventTitle = booking.EventTitle,
				CustomerId = booking.CustomerId,
				Customer = new CustomerDocument
				{
					Id = booking.Customer.Id,
					Name = booking.Customer.Name,
					Email = booking.Customer.Email,
					Phone = booking.Customer.Phone
				},
				Tickets = booking.Tickets.Select(t => new TicketDocument
				{
					Id = t.Id,
					Type = t.Type,
					Description = t.Description,
					Price = new MoneyDocument { Amount = t.Price.Amount, Currency = t.Price.Currency },
					Quantity = t.Quantity
				}).ToList(),
				TotalPrice = new MoneyDocument
				{
					Amount = booking.TotalPrice.Amount,
					Currency = booking.TotalPrice.Currency
				},
				Status = booking.Status.ToString(),
				BookingDate = booking.BookingDate,
				CancellationReason = booking.CancellationReason,
			};
		}

		public static Booking ToEntity(this BookingDocument document)
		{
			var tickets = document.Tickets.Select(t =>
				new Ticket(
					t.Id,
					t.Type,
					t.Description,
					new Money(t.Price.Amount, t.Price.Currency),
					t.Quantity
				));

			return Booking.FromPersistence(
				id: new BookingId(document.Id),
				eventId: document.EventId,
				eventTitle: document.EventTitle,
				customerId: document.CustomerId,
				customer: new CustomerInfo(
					document.Customer.Id,
					document.Customer.Name,
					document.Customer.Email,
					document.Customer.Phone
				),
				totalPrice: new Money(document.TotalPrice.Amount, document.TotalPrice.Currency),
				status: Enum.Parse<BookingStatus>(document.Status),
				bookingDate: document.BookingDate,
				cancellationReason: document.CancellationReason,
				tickets: tickets
			);
		}
	}
}

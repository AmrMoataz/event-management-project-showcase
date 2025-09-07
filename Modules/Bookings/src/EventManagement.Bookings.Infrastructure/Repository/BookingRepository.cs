using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Domain.Entities;
using EventManagement.Bookings.Infrastructure.Persistence;
using EventManagement.Bookings.Infrastructure.Persistence.Models;
using MongoDB.Driver;

namespace EventManagement.Bookings.Infrastructure.Repository
{
	public class BookingRepository : IBookingRepository
	{
		private readonly BookingDbContext _context;
		private readonly IMongoCollection<BookingDocument> _bookings;

		public BookingRepository(BookingDbContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
			_bookings = context.Bookings;
		}

		public async Task<Booking> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
		{
			var filter = Builders<BookingDocument>.Filter.Eq(b => b.Id, id);
			var bookingDoc = await _bookings.Find(filter).FirstOrDefaultAsync(cancellationToken);

			return bookingDoc?.ToEntity();
		}

		public async Task<IEnumerable<Booking>> GetByEventIdAsync(Guid eventId, CancellationToken cancellationToken = default)
		{
			var filter = Builders<BookingDocument>.Filter.Eq(b => b.EventId, eventId);
			var bookingDocs = await _bookings.Find(filter).ToListAsync(cancellationToken);

			return bookingDocs.Select(doc => doc.ToEntity());
		}

		public async Task<IEnumerable<Booking>> GetAllAsync(CancellationToken cancellationToken = default)
		{
			var bookingDocs = await _bookings.Find(_ => true).ToListAsync(cancellationToken);
			return bookingDocs.Select(doc => doc.ToEntity());
		}

		public async Task AddAsync(Booking booking, CancellationToken cancellationToken = default)
		{
			if (booking == null)
			{
				throw new ArgumentNullException(nameof(booking));
			}

			var bookingDoc = booking.ToDocument();
			await _bookings.InsertOneAsync(bookingDoc, cancellationToken: cancellationToken);

			// Save changes to publish domain events
			await _context.SaveChangesAsync(booking, cancellationToken);
		}

		public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
		{
			var filter = Builders<BookingDocument>.Filter.Eq(b => b.Id, id);
			return await _bookings.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
		}

		public async Task Update(Booking booking, CancellationToken cancellationToken = default)
		{
			if (booking == null)
			{
				throw new ArgumentNullException(nameof(booking));
			}

			var filter = Builders<BookingDocument>.Filter.Eq(b => b.Id, booking.Id.Value);
			var update = Builders<BookingDocument>.Update
				.Set(b => b.Status, booking.Status.ToString())
				.Set(b => b.Tickets, booking.Tickets.Select(t => new TicketDocument
				{
					Id = t.Id,
					Type = t.Type,
					Description = t.Description,
					Price = new MoneyDocument { Amount = t.Price.Amount, Currency = t.Price.Currency },
					Quantity = t.Quantity
				}).ToList())
				.Set(b => b.TotalPrice, new MoneyDocument
				{
					Amount = booking.TotalPrice.Amount,
					Currency = booking.TotalPrice.Currency
				});

			if (!string.IsNullOrEmpty(booking.CancellationReason))
			{
				update = update.Set(b => b.CancellationReason, booking.CancellationReason);
			}

			var result = _bookings.UpdateOne(
				Builders<BookingDocument>.Filter.And(
					Builders<BookingDocument>.Filter.Eq(b => b.Id, booking.Id.Value)
				),
				update
			);

			if (result.ModifiedCount == 0)
			{
				throw new InvalidOperationException("Failed to update booking");
			}

			await _context.SaveChangesAsync(booking, cancellationToken);
		}
	}
}

using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Infrastructure.Persistence;

namespace EventManagement.Bookings.Infrastructure.Repository
{
	public class BookingUnitOfWork(BookingDbContext context) : IBookingUnitOfWork
	{
		public IBookingRepository BookingRepository { get; private set; } = new BookingRepository(context);

		public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return true;
		}

		
	}
}

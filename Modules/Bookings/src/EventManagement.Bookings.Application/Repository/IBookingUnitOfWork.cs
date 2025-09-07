namespace EventManagement.Bookings.Application.Repository
{
	public interface IBookingUnitOfWork
	{
		IBookingRepository BookingRepository { get; }
		Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}

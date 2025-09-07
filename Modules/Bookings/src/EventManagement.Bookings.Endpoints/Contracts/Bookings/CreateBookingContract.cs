using EventManagement.Bookings.Domain.ValueObjects;

namespace EventManagement.Bookings.Endpoints.Contracts.Bookings
{
	public sealed record CreateBookingContract(
		Guid EventId,
		string CustomerId,
		string CustomerName,
		string CustomerEmail,
		string CustomerPhone);
	
}

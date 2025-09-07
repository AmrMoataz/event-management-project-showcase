using EventManagement.Bookings.Domain.Enums;
using EventManagement.Bookings.Domain.ValueObjects;

namespace EventManagement.Bookings.Application.Features.Bookings.DTOs
{
	public sealed record BookingDTO(
		Guid Id,
		string Title,
		CustomerInfo Customer,
		Money TotalPrice,
		BookingStatus Status,
		DateTimeOffset BookingDate);
}

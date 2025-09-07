using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Features.Bookings.DTOs;
using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Queries
{
	public sealed record GetBookingByIdQuery(
		BookingId Id) : ICommand<BookingDTO>;

	public class GetBookingByIdQueryHandler(
		ILogger<GetBookingByIdQuery> logger,
		IBookingUnitOfWork unitOfWork) : ICommandHandler<GetBookingByIdQuery, BookingDTO>
	{
		private readonly ILogger<GetBookingByIdQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
		private readonly IBookingUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

		public async Task<BookingDTO> Handle(GetBookingByIdQuery command, CancellationToken cancellationToken)
		{
			var booking = await _unitOfWork.BookingRepository.GetByIdAsync(command.Id.Value, cancellationToken);

			if (booking is null)
			{
				throw new EventManagementEntityNotFoundException("Booking not found");
			}

			return new BookingDTO(booking.Id.Value, booking.EventTitle, booking.Customer, booking.TotalPrice, booking.Status, booking.BookingDate);
		}
	}
}

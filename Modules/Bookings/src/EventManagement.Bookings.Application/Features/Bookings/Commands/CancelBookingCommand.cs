using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Commands
{
	public sealed record CancelBookingCommand(
		BookingId Id,
		string Reason) : ICommand;

	public class CancelBookingCommandHandler(
		ILogger<CancelBookingCommand> logger,
		IBookingUnitOfWork unitOfWork) : ICommandHandler<CancelBookingCommand>
	{
		private readonly ILogger<CancelBookingCommand> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
		private readonly IBookingUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

		public async Task Handle(CancelBookingCommand command, CancellationToken cancellationToken)
		{
			var booking = await _unitOfWork.BookingRepository.GetByIdAsync(command.Id.Value, cancellationToken);

			if (booking is null)
			{
				throw new EventManagementEntityNotFoundException("Booking not found");
			}

			booking.Cancel(command.Reason);

			await _unitOfWork.BookingRepository.Update(booking);
		}
	}
}

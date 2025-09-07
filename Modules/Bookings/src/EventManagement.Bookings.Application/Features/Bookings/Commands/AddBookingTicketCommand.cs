using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Commands
{
	public sealed record AddBookingTicketCommand(
		BookingId BookingId, int Quantity, string TicketType, string Description, decimal Price) : ICommand;

	public sealed record AddBookingTicketCommandHandler(
		ILogger<AddBookingTicketCommand> logger,
		IBookingUnitOfWork unitOfWork) : ICommandHandler<AddBookingTicketCommand>
	{
		private readonly IBookingUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
		private readonly ILogger<AddBookingTicketCommand> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task Handle(AddBookingTicketCommand command, CancellationToken cancellationToken)
		{
			var booking = await _unitOfWork.BookingRepository.GetByIdAsync(command.BookingId.Value, cancellationToken);

			if (booking is null)
			{
				throw new EventManagementEntityNotFoundException("Booking not found");
			}

			booking.AddTicket(command.Quantity, command.TicketType, command.Description, new Money(command.Price, "USD"));

			await _unitOfWork.BookingRepository.Update(booking);

			_logger.LogInformation("Added {Quantity} tickets to booking {BookingId}", command.Quantity, command.BookingId);
		}
	}
}

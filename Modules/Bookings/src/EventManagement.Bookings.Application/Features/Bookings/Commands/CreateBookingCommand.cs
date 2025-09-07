using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Repository;
using EventManagement.Bookings.Domain.Entities;
using EventManagement.Contracts.Events.Interfaces;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Commands
{
	public sealed record CreateBookingCommand(
		Guid EventId,
		string CustomerId,
		string CustomerName,
		string CustomerEmail,
		string CustomerPhone) : ICommand;

	public class CreateBookingCommandHandler(
		ILogger<CreateBookingCommand> logger,
		IEventAPI eventAPI,
		IBookingUnitOfWork unitOfWork,
		ISystemClock systemClock) : ICommandHandler<CreateBookingCommand>
	{
		private readonly ILogger<CreateBookingCommand> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
		private readonly IEventAPI _eventAPI = eventAPI ?? throw new ArgumentNullException(nameof(eventAPI));
		private readonly IBookingUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
		private readonly ISystemClock _systemClock = systemClock ?? throw new ArgumentNullException(nameof(systemClock));

		public async Task Handle(CreateBookingCommand command, CancellationToken cancellationToken)
		{
			var @event = await _eventAPI.GetEventForBookingAsync(new Contracts.Events.Messages.Queries.GetEventForBookingQuery(command.EventId));

			if (@event is null)
			{
				throw new EventManagementEntityNotFoundException("Event not found");
			}

			var utcNow = _systemClock.UtcNow;

			var booking = Booking.Create(
				@event.EventId,
				@event.EventName,
				new Domain.ValueObjects.CustomerInfo(command.CustomerId, command.CustomerName, command.CustomerEmail, command.CustomerPhone),
				utcNow);

			await _unitOfWork.BookingRepository.AddAsync(booking);
		}
	}
}

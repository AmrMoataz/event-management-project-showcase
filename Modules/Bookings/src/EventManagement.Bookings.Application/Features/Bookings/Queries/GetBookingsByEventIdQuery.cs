using Elnajjar.CQRS.Contracts;
using EventManagement.Bookings.Application.Features.Bookings.DTOs;
using EventManagement.Bookings.Application.Repository;
using EventManagement.Contracts.Events.Interfaces;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Bookings.Application.Features.Bookings.Queries
{
	public sealed record GetBookingsByEventIdQuery(
		Guid EventId) : ICommand<IReadOnlyCollection<BookingDTO>>;

	public class GetBookingsByEventIdQueryHandler(
		IEventAPI eventAPI,
		ILogger<GetBookingsByEventIdQuery> logger,
		IBookingUnitOfWork bookingUnitOfWork) : ICommandHandler<GetBookingsByEventIdQuery, IReadOnlyCollection<BookingDTO>>
	{
		private readonly IEventAPI _eventAPI = eventAPI ?? throw new ArgumentNullException(nameof(eventAPI));
		private readonly IBookingUnitOfWork _unitOfWork = bookingUnitOfWork ?? throw new ArgumentNullException(nameof(bookingUnitOfWork));
		private readonly ILogger<GetBookingsByEventIdQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task<IReadOnlyCollection<BookingDTO>> Handle(GetBookingsByEventIdQuery command, CancellationToken cancellationToken)
		{
			var @event = await _eventAPI.GetEventForBookingAsync(new Contracts.Events.Messages.Queries.GetEventForBookingQuery(command.EventId));

			if (@event is null)
			{
				throw new EventManagementEntityNotFoundException("Event not found");
			}

			var bookings = await _unitOfWork.BookingRepository.GetByEventIdAsync(command.EventId, cancellationToken);

			_logger.LogInformation("Found {Count} booking", bookings.Count());

			return bookings
			.Select(b => new BookingDTO(
				b.Id.Value,
				b.EventTitle,
				b.Customer,
				b.TotalPrice,
				b.Status,
				b.BookingDate))
			.ToList()
			.AsReadOnly();
		}
	}
}

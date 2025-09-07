using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Events.DTOs;
using EventManagement.Events.Application.Repository;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Events.Queries
{
	public sealed record GetEventByIdQuery(Domain.ValueObjects.EventId Id) : ICommand<EventDTO>;

	public sealed record GetEventByIdQueryHandler(
		ILogger<GetEventsQueryHandler> Logger,
		IEventUnitOfWork EventUnitOfWork) : ICommandHandler<GetEventByIdQuery, EventDTO>
	{
		private readonly ILogger<GetEventsQueryHandler> _logger = Logger ?? throw new ArgumentNullException(nameof(Logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = EventUnitOfWork ?? throw new ArgumentNullException(nameof(EventUnitOfWork));

		public async Task<EventDTO> Handle(GetEventByIdQuery command, CancellationToken cancellationToken)
		{
			var eventEntity = await _eventUnitOfWork.EventRepository.GetByIdAsync(command.Id);

			if (eventEntity is null) throw new EventManagementEntityNotFoundException("Event not found");

			_logger.LogInformation("Event Found");

			return new EventDTO(
				eventEntity.Id.Value,
				eventEntity.Name,
				eventEntity.Description,
				eventEntity.StartDate,
				eventEntity.EndDate,
				eventEntity.OrganizationId.Value,
				eventEntity.Address.Street,
				eventEntity.Address.City,
				eventEntity.Address.Country);
		}
	}
}

using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Events.DTOs;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Events.Queries
{
	public sealed record GetEventsByOrganizationIdQuery(OrganizationId organizationId) : ICommand<IReadOnlyCollection<EventDTO>>;

	public class GetEventsByOrganizationIdQueryHandler(
		ILogger<GetEventsQueryHandler> Logger,
		IEventUnitOfWork EventUnitOfWork) : ICommandHandler<GetEventsByOrganizationIdQuery, IReadOnlyCollection<EventDTO>>
	{
		private readonly ILogger<GetEventsQueryHandler> _logger = Logger ?? throw new ArgumentNullException(nameof(Logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = EventUnitOfWork ?? throw new ArgumentNullException(nameof(EventUnitOfWork));

		public async Task<IReadOnlyCollection<EventDTO>> Handle(GetEventsByOrganizationIdQuery command, CancellationToken cancellationToken)
		{
			var organizationExist = await _eventUnitOfWork.OrganizationRepository.ExistsAsync(command.organizationId);

			if (!organizationExist)
			{
				throw new EventManagementBadRequestException("Organization id is not valid");
			}

			var events = await _eventUnitOfWork.EventRepository.GetByOrganizationId(command.organizationId);

			_logger.LogInformation("Found {Count} event", events.Count);

			return events.Select(e => new EventDTO(
				e.Id.Value,
				e.Name,
				e.Description,
				e.StartDate,
				e.EndDate,
				e.OrganizationId.Value,
				e.Address.Street,
				e.Address.City,
				e.Address.Country)).ToList().AsReadOnly();
		}
	}
}

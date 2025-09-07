using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Events.DTOs;
using EventManagement.Events.Application.Repository;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Events.Queries
{
	public sealed record GetEventsQuery : ICommand<IReadOnlyCollection<EventDTO>>;

	public sealed record GetEventsQueryHandler(
		ILogger<GetEventsQueryHandler> Logger,
		IEventUnitOfWork EventUnitOfWork) : ICommandHandler<GetEventsQuery, IReadOnlyCollection<EventDTO>>
	{
		private readonly ILogger<GetEventsQueryHandler> _logger = Logger ?? throw new ArgumentNullException(nameof(Logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = EventUnitOfWork ?? throw new ArgumentNullException(nameof(EventUnitOfWork));

		public async Task<IReadOnlyCollection<EventDTO>> Handle(GetEventsQuery command, CancellationToken cancellationToken)
		{
			var events = await _eventUnitOfWork.EventRepository.GetAllAsync();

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

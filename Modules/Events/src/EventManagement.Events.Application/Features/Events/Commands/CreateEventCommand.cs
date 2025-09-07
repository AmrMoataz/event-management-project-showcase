using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Events.Commands
{
	public sealed record CreateEventCommand(
		string Name,
		string Description,
		DateTimeOffset StartDate,
		DateTimeOffset EndDate,
		OrganizationId OrganizationId,
		string Street,
		string City,
		string Country) : ICommand;

	public class CreateEventCommandHandler(
		ILogger<CreateEventCommand> Logger,
		IEventUnitOfWork EventUnitOfWork,
		ISystemClock SystemClock) : ICommandHandler<CreateEventCommand>
	{
		private readonly ILogger<CreateEventCommand> _logger = Logger ?? throw new ArgumentNullException(nameof(Logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = EventUnitOfWork ?? throw new ArgumentNullException(nameof(EventUnitOfWork));
		private readonly ISystemClock _systemClock = SystemClock ?? throw new ArgumentNullException(nameof(SystemClock));

		public async Task Handle(CreateEventCommand command, CancellationToken cancellationToken)
		{
			var organization = await _eventUnitOfWork.OrganizationRepository.GetByIdAsync(command.OrganizationId);

			if (organization is null)
			{
				throw new EventManagementBadRequestException("Organization id is not valid");
			}

			var utcNow = _systemClock.UtcNow;

			var eventEntity = Event.Create(
				command.Name,
				command.Description,
				command.Street,
				command.City,
				command.Country,
				command.StartDate,
				command.EndDate,
				organization,
				utcNow);

			_eventUnitOfWork.EventRepository.Add(eventEntity);
			await _eventUnitOfWork.SaveChangesAsync(cancellationToken);

			_logger.LogInformation("Event {EventId} created", eventEntity.Id);
		}
	}
}

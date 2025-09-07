using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Repository;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Events.Commands
{
	public sealed record DeleteEventCommand(Domain.ValueObjects.EventId Id) : ICommand;

	public class DeleteEventCommandHandler(
		ILogger<DeleteEventCommand> Logger,
		IEventUnitOfWork EventUnitOfWork) : ICommandHandler<DeleteEventCommand>
	{
		private readonly ILogger<DeleteEventCommand> _logger = Logger ?? throw new ArgumentNullException(nameof(Logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = EventUnitOfWork ?? throw new ArgumentNullException(nameof(EventUnitOfWork));

		public async Task Handle(DeleteEventCommand command, CancellationToken cancellationToken)
		{
			var eventEntity = await _eventUnitOfWork.EventRepository.GetByIdAsync(command.Id);

			if (eventEntity is null )
			{
				throw new EventManagementEntityNotFoundException("Evnet not found");
			}

			_eventUnitOfWork.EventRepository.Remove(eventEntity);
			await _eventUnitOfWork.SaveChangesAsync(cancellationToken);

			_logger.LogInformation("Event deleted successfully");
		}
	}
}

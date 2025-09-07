using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.Queries;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Oragnizations.Commands
{
	public sealed record DeleteOrganizationCommand(OrganizationId Id) : ICommand;

	public class DeleteOrganizationCommandHandler(
		ILogger<GetOrganizationsQuery> logger,
		IEventUnitOfWork eventUnitOfWork) : ICommandHandler<DeleteOrganizationCommand>
	{
		private readonly IEventUnitOfWork _eventUnitOfWork = eventUnitOfWork ?? throw new ArgumentNullException(nameof(eventUnitOfWork));
		private readonly ILogger<GetOrganizationsQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task Handle(DeleteOrganizationCommand command, CancellationToken cancellationToken)
		{
			var organization = await _eventUnitOfWork.OrganizationRepository.GetByIdAsync(command.Id);

			if (organization is null)
			{
				throw new EventManagementEntityNotFoundException("Organization not found");
			}

			_eventUnitOfWork.OrganizationRepository.Remove(organization);
			await _eventUnitOfWork.SaveChangesAsync(cancellationToken);

			_logger.LogInformation("Organization deleted successfully");
		}
	}
}

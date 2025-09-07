using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.Queries;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Oragnizations.Commands
{
	public sealed record UpdateOrganizationCommand(OrganizationId Id, string NewName) : ICommand;

	public sealed record UpdateOrganizationCommandHandler(
		ILogger<GetOrganizationsQuery> logger,
		IEventUnitOfWork eventUnitOfWork) : ICommandHandler<UpdateOrganizationCommand>
	{
		private readonly IEventUnitOfWork _eventUnitOfWork = eventUnitOfWork ?? throw new ArgumentNullException(nameof(eventUnitOfWork));
		private readonly ILogger<GetOrganizationsQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task Handle(UpdateOrganizationCommand command, CancellationToken cancellationToken)
		{
			var organization = await _eventUnitOfWork.OrganizationRepository.GetByIdAsync(command.Id);

			if (organization is null)
			{
				throw new EventManagementEntityNotFoundException("Organization not found");
			}

			var otherOrganizations = await _eventUnitOfWork.OrganizationRepository.GetAllAsync();
			var otherOrganizationsNames = otherOrganizations
				.Where(o => o.Id != organization.Id)
				.Select(o => o.Name).ToHashSet();

			organization.Update(command.NewName, otherOrganizationsNames.ToList());

			_eventUnitOfWork.OrganizationRepository.Update(organization);
			await _eventUnitOfWork.SaveChangesAsync(cancellationToken);

			_logger.LogInformation("Organization updated");
		}
	}
}

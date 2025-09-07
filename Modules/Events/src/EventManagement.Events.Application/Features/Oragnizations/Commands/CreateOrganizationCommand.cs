using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.Queries;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Oragnizations.Commands
{
	public sealed record CreateOrganizationCommand(string Name) : ICommand;

	public sealed record CreateOrganizationCommandHandler(
		ILogger<GetOrganizationsQuery> logger,
		IEventUnitOfWork eventUnitOfWork): ICommandHandler<CreateOrganizationCommand>
	{
		private readonly IEventUnitOfWork _eventUnitOfWork = eventUnitOfWork ?? throw new ArgumentNullException(nameof(eventUnitOfWork));
		private readonly ILogger<GetOrganizationsQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task Handle(CreateOrganizationCommand command, CancellationToken cancellationToken)
		{
			var otherOrganizations = await _eventUnitOfWork.OrganizationRepository.GetAllAsync();
			var otherOrganizationsNames = otherOrganizations.Select(o => o.Name).ToHashSet();

			var newOrganization = Organization.Create(command.Name, otherOrganizationsNames.ToList());

			_eventUnitOfWork.OrganizationRepository.Add(newOrganization);
			await _eventUnitOfWork.SaveChangesAsync(cancellationToken);

			_logger.LogInformation("Organization created");
		}
	}
}

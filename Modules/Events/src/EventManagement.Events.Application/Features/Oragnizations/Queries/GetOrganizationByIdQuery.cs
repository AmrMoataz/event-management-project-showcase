using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.DTOs;
using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain.DomainExceptions;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Oragnizations.Queries
{
	public sealed record GetOrganizationByIdQuery(OrganizationId OrganizationId) : ICommand<OrganizationDTO>;

	public class GetOrganizationByIdQueryHandler(
		ILogger<GetOrganizationByIdQueryHandler> logger,
		IEventUnitOfWork eventUnitOfWork) : ICommandHandler<GetOrganizationByIdQuery, OrganizationDTO>
	{
		private readonly ILogger<GetOrganizationByIdQueryHandler> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
		private readonly IEventUnitOfWork _eventUnitOfWork = eventUnitOfWork ?? throw new ArgumentNullException(nameof(eventUnitOfWork));

		public async Task<OrganizationDTO> Handle(GetOrganizationByIdQuery command, CancellationToken cancellationToken)
		{
			var organization = await _eventUnitOfWork.OrganizationRepository.GetByIdAsync(command.OrganizationId);

			if (organization is null)
			{
				throw new EventManagementEntityNotFoundException("Organization not found");
			}

			_logger.LogInformation("Found organization");
			return new OrganizationDTO(organization.Id.Value, organization.Name);
		}
	}
}

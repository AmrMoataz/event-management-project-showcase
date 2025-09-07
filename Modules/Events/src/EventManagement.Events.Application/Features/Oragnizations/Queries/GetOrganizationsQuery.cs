using Elnajjar.CQRS.Contracts;
using EventManagement.Events.Application.Features.Oragnizations.DTOs;
using EventManagement.Events.Application.Repository;
using Microsoft.Extensions.Logging;

namespace EventManagement.Events.Application.Features.Oragnizations.Queries
{
	public sealed record GetOrganizationsQuery : ICommand<IReadOnlyCollection<OrganizationDTO>>;

	public class GetOrganizationsQueryHandler(
		ILogger<GetOrganizationsQuery> logger,
		IEventUnitOfWork eventUnitOfWork) : ICommandHandler<GetOrganizationsQuery, IReadOnlyCollection<OrganizationDTO>>
	{
		private readonly IEventUnitOfWork _eventUnitOfWork = eventUnitOfWork ?? throw new ArgumentNullException(nameof(eventUnitOfWork));
		private readonly ILogger<GetOrganizationsQuery> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

		public async Task<IReadOnlyCollection<OrganizationDTO>> Handle(GetOrganizationsQuery command, CancellationToken cancellationToken)
		{
			var organizations = await _eventUnitOfWork.OrganizationRepository.GetAllAsync();

			_logger.LogInformation("Found {Count} organizations", organizations.Count);

			return organizations
				.Select(o => new OrganizationDTO(o.Id.Value, o.Name))
				.ToList()
				.AsReadOnly();
		}
	}
}
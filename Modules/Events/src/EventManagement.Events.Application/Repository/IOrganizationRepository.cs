using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;

namespace EventManagement.Events.Application.Repository
{
	public interface IOrganizationRepository
	{
		void Add(Organization newOrganization);
		Task<bool> ExistsAsync(OrganizationId organizationId);
		Task<IReadOnlyCollection<Organization>> GetAllAsync();
		Task<Organization> GetByIdAsync(OrganizationId organizationId);
		void Remove(Organization organization);
		void Update(Organization organization);
	}
}

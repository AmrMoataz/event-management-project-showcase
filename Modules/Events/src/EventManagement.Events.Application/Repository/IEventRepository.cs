
using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;

namespace EventManagement.Events.Application.Repository
{
	public interface IEventRepository
	{
		void Add(Event eventEntity);
		Task<IReadOnlyCollection<Event>> GetAllAsync();
		Task<Event> GetByIdAsync(EventId id);
		Task<IReadOnlyCollection<Event>> GetByOrganizationId(OrganizationId organizationId);
		void Remove(Event eventEntity);
	}
}

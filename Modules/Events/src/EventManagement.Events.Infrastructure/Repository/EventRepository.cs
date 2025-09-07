using EventManagement.Events.Application.Repository;
using EventManagement.Events.Domain.Entities;
using EventManagement.Events.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Events.Infrastructure.Repository
{
	public class EventRepository(EventsDbContext context) : IEventRepository
	{
		private readonly EventsDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
		private readonly DbSet<Event> _eventSet = context.Set<Event>();


		public void Add(Event eventEntity)
		{
			_eventSet.Add(eventEntity);
		}

		public async Task<IReadOnlyCollection<Event>> GetAllAsync()
		{
			return await _eventSet.
				AsNoTracking()
				.ToListAsync();
		}

		public async Task<Event> GetByIdAsync(EventId id)
		{
			var @event = await _eventSet
				.AsNoTracking()
				.SingleOrDefaultAsync(o => o.Id == id);

			return @event;
		}

		public async Task<IReadOnlyCollection<Event>> GetByOrganizationId(OrganizationId organizationId)
		{
			var @event = await _eventSet
				.AsNoTracking()
				.Where(o => o.OrganizationId == organizationId)
				.ToListAsync();

			return @event;
		}

		public void Remove(Event eventEntity)
		{
			_eventSet.Remove(eventEntity);
		}
	}
}

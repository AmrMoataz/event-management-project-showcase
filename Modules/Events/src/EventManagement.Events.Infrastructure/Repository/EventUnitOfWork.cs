using EventManagement.Events.Application.Repository;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Events.Infrastructure.Repository
{
	public class EventUnitOfWork(EventsDbContext context) : IEventUnitOfWork
	{
		public IEventRepository EventRepository { get; private set; } = new EventRepository(context);

		public IOrganizationRepository OrganizationRepository { get; private set; } = new OrganizationRepository(context);

		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return await context.SaveChangesAsync(cancellationToken);
		}

		public void Migrate()
		{
			context.Database.Migrate();
		}
	}
}

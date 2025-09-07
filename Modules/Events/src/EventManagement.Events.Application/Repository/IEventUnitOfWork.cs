namespace EventManagement.Events.Application.Repository
{
	public interface IEventUnitOfWork
	{
		public IEventRepository EventRepository { get; }
		public IOrganizationRepository OrganizationRepository { get; }

		public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
		void Migrate();
	}
}

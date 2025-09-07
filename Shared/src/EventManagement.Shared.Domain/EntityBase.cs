using EventManagement.Shared.Domain.EmbeddedEntities;

namespace EventManagement.Shared.Domain
{
	public abstract class EntityBase
	{
		private readonly List<DomainEvent> _domainEvents = [];
		private readonly List<EntityActivityLog> _activityLogs = [];

		public Guid CreatedById { get; private set; }
		public DateTimeOffset CreatedAt { get; private set; }
		public Guid UpdatedById { get; private set; }
		public DateTimeOffset UpdatedAt { get; private set; }

		public IReadOnlyCollection<DomainEvent> GetDomainEvents() => _domainEvents;
		public IReadOnlyCollection<EntityActivityLog> GetActivityLogs() => _activityLogs;

		public void RaiseDomainEvent(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
		public void ClearDomainEvents() => _domainEvents.Clear();

		public void SetUpdated(Guid id, DateTimeOffset updatedAt)
		{
			UpdatedAt = updatedAt;
			UpdatedById = id;
		}

		public void SetCreated(Guid id, DateTimeOffset createdAt)
		{
			CreatedAt = createdAt;
			CreatedById = id;
		}

		public void AddActivityLog(EntityActivityLog activityLog) => _activityLogs.Add(activityLog);
	}
}

using EventManagement.Events.Domain.DomainEvents;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain;
using EventManagement.Shared.Domain.DomainExceptions;

namespace EventManagement.Events.Domain.Entities
{
	public class Organization : EntityBase
	{
		private readonly HashSet<Event> _events = new();

		public OrganizationId Id { get; init; }
		public string Name { get; private set; }

		public virtual IReadOnlyCollection<Event> Events => _events.ToList().AsReadOnly();

		public static Organization Create(string newName, IList<string> otherOrganizationNames)
		{
			_ = newName ?? throw new EventManagementBadRequestException($"{nameof(newName)} is required");

			if (otherOrganizationNames.Contains(newName, StringComparer.InvariantCultureIgnoreCase))
			{
				throw new EventManagementBadRequestException($"{nameof(newName)} already exists for another organization");
			}

			var organization = new Organization()
			{
				Id = new OrganizationId(Guid.NewGuid()),
			};
			organization.Name = newName;

			organization.RaiseDomainEvent(new OrganizationCreatedDomainEvent(organization.Id, Guid.NewGuid()));
			return organization;
		}

		public void Update(string newName, List<string> otherOrganizationNames)
		{
			_ = newName ?? throw new EventManagementBadRequestException($"{nameof(newName)} is required");

			if (otherOrganizationNames.Contains(newName, StringComparer.InvariantCultureIgnoreCase))
			{
				throw new EventManagementBadRequestException($"{nameof(newName)} already exists for another organization");
			}

			var oldName = Name;
			Name = newName;

			RaiseDomainEvent(new OrganizationUpdatedDomainEvent(Id, oldName, Guid.NewGuid()));
		}
	}
}

using EventManagement.Events.Domain.DomainEvents;
using EventManagement.Events.Domain.ValueObjects;
using EventManagement.Shared.Domain;
using EventManagement.Shared.Domain.DomainExceptions;

namespace EventManagement.Events.Domain.Entities
{
	public class Event : EntityBase
	{
		public EventId Id { get; init; }
		public string Name { get; private set; }
		public string Description { get; private set; }
		public EventAddress Address { get; private set; }
		public DateTimeOffset StartDate { get; private set; }
		public DateTimeOffset EndDate { get; private set; }
		public OrganizationId OrganizationId { get; private set; }

		public virtual Organization Organization { get; private set; }

		public static Event Create(
			string name,
			string description,
			string street,
			string city,
			string country,
			DateTimeOffset startDate,
			DateTimeOffset endDate,
			Organization organization,
			DateTimeOffset utcNow)
		{
			_ = name ?? throw new EventManagementBadRequestException($"{nameof(name)} is required");
			_ = description ?? throw new EventManagementBadRequestException($"{nameof(description)} is required");
			_ = street ?? throw new EventManagementBadRequestException($"{nameof(street)} is required");
			_ = city ?? throw new EventManagementBadRequestException($"{nameof(city)} is required");
			_ = country ?? throw new EventManagementBadRequestException($"{nameof(country)} is required");
			_ = description ?? throw new EventManagementBadRequestException($"{nameof(description)} is required");
			_ = organization ?? throw new EventManagementBadRequestException($"{nameof(organization)} is required");

			if (startDate <= utcNow || endDate <= utcNow)
			{
				throw new EventManagementBadRequestException("Event can't be created in the past");
			}

			if (endDate <= startDate)
			{
				throw new EventManagementBadRequestException("End date must be more than start date");
			}

			var newEvent = new Event()
			{
				Id = new EventId(Guid.NewGuid()),
			};

			newEvent.Name = name;
			newEvent.Description = description;
			newEvent.Address = new EventAddress() { City = city, Country = country, Street = street };
			newEvent.EndDate = endDate;
			newEvent.OrganizationId = organization.Id;
			newEvent.StartDate = startDate;

			newEvent.RaiseDomainEvent(new EventCreatedDomainEvent(newEvent.Id, Guid.NewGuid()));
			organization.RaiseDomainEvent(new OrganizationEventAddedDomainEvent(organization.Id, newEvent.Id, Guid.NewGuid()));

			return newEvent;
		}
	}
}

namespace EventManagement.Events.Endpoints.Contracts.Events
{
	public sealed record CreateEventContract(
		string Name,
		string Description,
		DateTime StartDate,
		DateTime EndDate,
		Guid OrganizationId,
		string street,
		string city,
		string country);
}

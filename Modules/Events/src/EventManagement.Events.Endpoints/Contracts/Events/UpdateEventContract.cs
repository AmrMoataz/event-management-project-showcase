namespace EventManagement.Events.Endpoints.Contracts.Events
{
	public sealed record UpdateEventContract(
		string Name,
		string Description,
		DateTime StartDate,
		DateTime EndDate,
		string street,
		string city,
		string country);
}

namespace EventManagement.Events.Application.Features.Events.DTOs
{
	public sealed record EventDTO(
		Guid Id,
		string Name,
		string Description,
		DateTimeOffset StartDate,
		DateTimeOffset EndDate,
		Guid OrganizationId,
		string Street,
		string City,
		string Country);
	
}

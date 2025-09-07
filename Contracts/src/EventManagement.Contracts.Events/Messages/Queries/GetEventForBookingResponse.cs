namespace EventManagement.Contracts.Events.Messages.Queries
{
	public sealed record GetEventForBookingResponse(Guid EventId, string EventName);
}

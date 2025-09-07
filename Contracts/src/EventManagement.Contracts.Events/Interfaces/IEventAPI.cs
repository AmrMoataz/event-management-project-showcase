using EventManagement.Contracts.Events.Messages.Queries;

namespace EventManagement.Contracts.Events.Interfaces
{
	public interface IEventAPI
	{
		public Task<GetEventForBookingResponse> GetEventForBookingAsync(GetEventForBookingQuery query);
	}
}
